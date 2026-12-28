using Monsajem_Incs.Convertors;
using Monsajem_Incs.Database.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using WebAssembly.Browser.DOM;
using WebAssembly.Browser.MonsajemDomHelpers;

namespace Monsajem_Incs.Views2
{
    /// <summary>
    /// A small CRUD view for a Monsajem Table.
    /// No HTML view classes, field-name conventions or separate page registration are required.
    /// </summary>
    public sealed class TableView<ValueType, KeyType>
        where KeyType : IComparable<KeyType>
    {
        private sealed class FieldDefinition
        {
            public string Title;
            public Func<ValueType, object> Read;
            public Action<object, object> Write;
            public Func<string, object> Parse;
            public Func<object, string> Format;
        }

        private readonly Table<ValueType, KeyType> _table;
        private readonly List<FieldDefinition> _fields = new List<FieldDefinition>();
        private Func<ValueType, string, bool> _search;
        private Func<ValueType, ValueType> _newItem;
        private string _query = "";
        private string _title = "اطلاعات";
        private HTMLElement _root;
        private HTMLElement _listHost;
        private HTMLElement _formHost;
        private HTMLElement _messageHost;

        public TableView(Table<ValueType, KeyType> table)
        {
            _table = table ?? throw new ArgumentNullException(nameof(table));
        }

        /// <summary>The heading displayed above the table.</summary>
        public TableView<ValueType, KeyType> Title(string title)
        {
            _title = title ?? "";
            return this;
        }

        /// <summary>
        /// Adds one field to both the list and the add/edit form.
        /// The selected field/property must have a Monsajem string converter.
        /// </summary>
        public TableView<ValueType, KeyType> Field<TField>(
            string title,
            Expression<Func<ValueType, TField>> selector)
        {
            if (selector == null)
                throw new ArgumentNullException(nameof(selector));

            var member = GetDirectMember(selector);
            var memberType = GetMemberType(member);
            var nullableType = Nullable.GetUnderlyingType(memberType);
            var converterType = nullableType ?? memberType;
            var converter = converterType.GetStringConvertors();

            if (!converter.IsReadableConvertor)
                throw new NotSupportedException(
                    $"Field '{member.Name}' ({memberType.FullName}) has no readable Monsajem string converter. " +
                    "Use the Field(..., parse, format) overload or omit this field.");

            EnsureWritable(member);

            _fields.Add(new FieldDefinition
            {
                Title = string.IsNullOrWhiteSpace(title) ? member.Name : title,
                Read = value => GetMemberValue(member, value),
                Write = (target, value) => SetMemberValue(member, target, value),
                Parse = text => nullableType != null && string.IsNullOrWhiteSpace(text)
                    ? null
                    : converter.ConvertorFromString(text),
                Format = converter.ConvertorToString
            });

            return this;
        }

        /// <summary>
        /// Adds a field with explicit text parsing and formatting. Use this for enums,
        /// booleans, dates, custom value types, or culture-specific number formats.
        /// </summary>
        public TableView<ValueType, KeyType> Field<TField>(
            string title,
            Expression<Func<ValueType, TField>> selector,
            Func<string, TField> parse,
            Func<TField, string> format)
        {
            if (selector == null)
                throw new ArgumentNullException(nameof(selector));
            if (parse == null)
                throw new ArgumentNullException(nameof(parse));
            if (format == null)
                throw new ArgumentNullException(nameof(format));

            var member = GetDirectMember(selector);
            EnsureWritable(member);

            _fields.Add(new FieldDefinition
            {
                Title = string.IsNullOrWhiteSpace(title) ? member.Name : title,
                Read = value => GetMemberValue(member, value),
                Write = (target, value) => SetMemberValue(member, target, value),
                Parse = text => parse(text),
                Format = value => format((TField)value)
            });

            return this;
        }

        /// <summary>
        /// Sets how a new record is initialized before field values are applied.
        /// Use this to assign a key or default values that are not exposed as form fields.
        /// </summary>
        public TableView<ValueType, KeyType> NewItem(
            Func<ValueType, ValueType> factory)
        {
            _newItem = factory ?? throw new ArgumentNullException(nameof(factory));
            return this;
        }

        /// <summary>
        /// Adds custom filtering. Return true when an item should remain visible.
        /// Without this callback, configured fields are searched automatically.
        /// </summary>
        public TableView<ValueType, KeyType> Search(
            Func<ValueType, string, bool> predicate)
        {
            _search = predicate;
            return this;
        }

        /// <summary>Builds and returns the complete DOM view.</summary>
        public HTMLElement Render()
        {
            if (_fields.Count == 0)
                throw new InvalidOperationException(
                    "Add at least one field with Field(...) before rendering the table view.");

            _root = Element("section", "mv2-root");
            _root.SetAttribute("dir", "rtl");

            var style = Element("style", "mv2-style");
            style.TextContent = @"
.mv2-root{box-sizing:border-box;direction:rtl;font-family:inherit;color:#20242a;display:block;width:100%;line-height:1.55}
.mv2-root *{box-sizing:border-box}
.mv2-root .mv2-header{display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap;margin-bottom:14px}
.mv2-root .mv2-title{font-size:1.2rem;font-weight:700;margin:0}
.mv2-root .mv2-controls,.mv2-root .mv2-actions{display:flex;gap:8px;align-items:center;flex-wrap:wrap}
.mv2-root .mv2-search,.mv2-root .mv2-input{font:inherit;min-width:190px;max-width:100%;padding:9px 11px;border:1px solid #cbd1d8;border-radius:8px;background:#fff;color:inherit}
.mv2-root .mv2-list{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,280px),1fr));gap:10px}
.mv2-root .mv2-card,.mv2-root .mv2-form,.mv2-root .mv2-confirm{border:1px solid #dfe3e8;border-radius:10px;padding:13px;background:#fff;box-shadow:0 1px 3px rgba(0,0,0,.04)}
.mv2-root .mv2-card{display:flex;flex-direction:column;gap:9px}
.mv2-root .mv2-field{display:grid;grid-template-columns:minmax(90px,1fr) minmax(0,2fr);gap:10px}
.mv2-root .mv2-label{color:#626b76;font-size:.92em}
.mv2-root .mv2-value{overflow-wrap:anywhere}
.mv2-root .mv2-actions{margin-top:5px}
.mv2-root button{font:inherit;cursor:pointer;border:1px solid transparent;border-radius:8px;padding:8px 12px}
.mv2-root .mv2-primary{background:#2457a7;color:#fff}
.mv2-root .mv2-secondary{background:#f1f3f5;border-color:#dfe3e8;color:#20242a}
.mv2-root .mv2-danger{background:#fff1f0;border-color:#f1c7c3;color:#9e2922}
.mv2-root .mv2-message{margin:8px 0;color:#23613b}
.mv2-root .mv2-form-host{margin:10px 0}
.mv2-root .mv2-form{display:grid;gap:12px}
.mv2-root .mv2-form-title{margin:0;font-size:1.05rem}
.mv2-root .mv2-input-row{display:grid;gap:5px}
.mv2-root .mv2-input-label{font-size:.92em;color:#626b76}
.mv2-root .mv2-input{width:100%}
.mv2-root .mv2-confirm{display:flex;justify-content:space-between;gap:12px;align-items:center;flex-wrap:wrap}
.mv2-root .mv2-empty{padding:18px;text-align:center;color:#68717c;border:1px dashed #cbd1d8;border-radius:10px}
@media(max-width:520px){.mv2-root .mv2-header{align-items:stretch}.mv2-root .mv2-controls{width:100%}.mv2-root .mv2-search{flex:1;min-width:0}.mv2-root .mv2-field{grid-template-columns:1fr;gap:2px}}
";
            _root.AppendChild(style);

            var header = Element("div", "mv2-header");
            var heading = Element("h2", "mv2-title");
            heading.TextContent = _title;
            header.AppendChild(heading);

            var controls = Element("div", "mv2-controls");
            var search = js.Document.CreateElement<HTMLInputElement>();
            search.Type = InputElementType.Text;
            search.Placeholder = "جست‌وجو...";
            search.SetAttribute("aria-label", "جست‌وجو");
            search.SetAttribute("class", "mv2-search");
            search.OnInput += (sender, args) =>
            {
                _query = search.NodeValue ?? "";
                RefreshList();
            };
            controls.AppendChild(search);

            controls.AppendChild(Button("افزودن مورد جدید", () => OpenForm(false, default(KeyType), default(ValueType)), "mv2-primary"));
            header.AppendChild(controls);
            _root.AppendChild(header);

            _messageHost = Element("div", "mv2-message");
            _formHost = Element("div", "mv2-form-host");
            _listHost = Element("div", "mv2-list");

            _root.AppendChild(_messageHost);
            _root.AppendChild(_formHost);
            _root.AppendChild(_listHost);

            RefreshList();
            return _root;
        }

        private void RefreshList()
        {
            if (_listHost == null)
                return;

            _listHost.InnerHtml = "";
            var count = 0;

            foreach (var value in _table.Select(item => item.Value))
            {
                if (!Matches(value))
                    continue;

                count++;
                var key = _table.GetKey(value);
                var card = Element("article", "mv2-card");

                foreach (var field in _fields)
                {
                    var line = Element("div", "mv2-field");
                    var label = Element("span", "mv2-label");
                    label.TextContent = field.Title;
                    var content = Element("span", "mv2-value");
                    var raw = field.Read(value);
                    content.TextContent = raw == null ? "—" : field.Format(raw) ?? "";
                    line.AppendChild(label);
                    line.AppendChild(content);
                    card.AppendChild(line);
                }

                var actions = Element("div", "mv2-actions");
                actions.AppendChild(Button("ویرایش", () => OpenForm(true, key, value), "mv2-secondary"));
                actions.AppendChild(Button("حذف", () => ConfirmDelete(key), "mv2-danger"));
                card.AppendChild(actions);

                _listHost.AppendChild(card);
            }

            if (count == 0)
            {
                var empty = Element("div", "mv2-empty");
                empty.TextContent = string.IsNullOrWhiteSpace(_query)
                    ? "هنوز موردی ثبت نشده است."
                    : "موردی با این عبارت پیدا نشد.";
                _listHost.AppendChild(empty);
            }
        }

        private bool Matches(ValueType value)
        {
            if (string.IsNullOrWhiteSpace(_query))
                return true;

            if (_search != null)
                return _search(value, _query);

            foreach (var field in _fields)
            {
                var raw = field.Read(value);
                if (raw != null)
                {
                    var formatted = field.Format(raw);
                    if (formatted != null &&
                        formatted.IndexOf(_query, StringComparison.OrdinalIgnoreCase) >= 0)
                        return true;
                }
            }

            return false;
        }

        private void OpenForm(bool editing, KeyType key, ValueType oldValue)
        {
            _messageHost.TextContent = "";
            _formHost.InnerHtml = "";

            var form = Element("section", "mv2-form");
            var heading = Element("h3", "mv2-form-title");
            heading.TextContent = editing ? "ویرایش مورد" : "افزودن مورد";
            form.AppendChild(heading);

            var inputs = new List<(FieldDefinition Field, HTMLInputElement Input)>();

            foreach (var field in _fields)
            {
                var row = Element("div", "mv2-input-row");
                var label = Element("label", "mv2-input-label");
                label.TextContent = field.Title;

                var input = js.Document.CreateElement<HTMLInputElement>();
                input.Type = InputElementType.Text;
                input.SetAttribute("class", "mv2-input");
                input.Placeholder = field.Title;

                if (editing)
                {
                    var raw = field.Read(oldValue);
                    input.NodeValue = raw == null ? "" : field.Format(raw) ?? "";
                }

                row.AppendChild(label);
                row.AppendChild(input);
                form.AppendChild(row);
                inputs.Add((field, input));
            }

            var actions = Element("div", "mv2-actions");
            actions.AppendChild(Button("ذخیره", () =>
            {
                try
                {
                    if (editing)
                    {
                        _table.Update(key, old =>
                        {
                            return ApplyInputs(old, inputs);
                        });
                    }
                    else
                    {
                        _table.Insert(value =>
                        {
                            var created = _newItem == null ? value : _newItem(value);
                            return ApplyInputs(created, inputs);
                        });
                    }
                }
                catch (Exception error)
                {
                    _messageHost.TextContent = "ذخیره انجام نشد: " + error.Message;
                    return;
                }

                _formHost.InnerHtml = "";
                _messageHost.TextContent = editing ? "تغییرات ذخیره شد." : "مورد جدید ثبت شد.";
                try
                {
                    RefreshList();
                }
                catch (Exception error)
                {
                    _messageHost.TextContent =
                        "ذخیره انجام شد، اما تازه‌سازی فهرست با خطا روبه‌رو شد: " + error.Message;
                }
            }, "mv2-primary"));

            actions.AppendChild(Button("انصراف", () => _formHost.InnerHtml = "", "mv2-secondary"));
            form.AppendChild(actions);
            _formHost.AppendChild(form);
        }

        private static ValueType ApplyInputs(
            ValueType target,
            List<(FieldDefinition Field, HTMLInputElement Input)> inputs)
        {
            // Boxing lets the same implementation update reference and value types.
            // For structs, unboxing at the end returns the modified value to Table.Update.
            object boxed = target;
            if (boxed == null)
                throw new InvalidOperationException("The record factory returned null.");

            foreach (var item in inputs)
            {
                var text = item.Input.NodeValue ?? "";
                var value = item.Field.Parse(text);
                item.Field.Write(boxed, value);
            }

            return (ValueType)boxed;
        }

        private void ConfirmDelete(KeyType key)
        {
            _messageHost.TextContent = "";
            _formHost.InnerHtml = "";

            var confirmation = Element("div", "mv2-confirm");
            var text = Element("span", "mv2-confirm-text");
            var isPartOfTable = _table is PartOfTable<ValueType, KeyType>;
            text.TextContent = isPartOfTable
                ? "این عملیات رکورد را از جدول اصلی هم حذف می‌کند؛ فقط ارتباط را جدا نمی‌کند. ادامه می‌دهید؟"
                : "این مورد حذف شود؟";
            confirmation.AppendChild(text);

            var actions = Element("div", "mv2-actions");
            actions.AppendChild(Button(
                isPartOfTable ? "بله، رکورد اصلی حذف شود" : "بله، حذف شود", () =>
            {
                try
                {
                    DeleteItem(key);
                }
                catch (Exception error)
                {
                    _messageHost.TextContent = "حذف انجام نشد: " + error.Message;
                    return;
                }

                _formHost.InnerHtml = "";
                _messageHost.TextContent = isPartOfTable ? "رکورد از جدول اصلی حذف شد." : "مورد حذف شد.";
                try
                {
                    RefreshList();
                }
                catch (Exception error)
                {
                    _messageHost.TextContent =
                        "حذف انجام شد، اما تازه‌سازی فهرست با خطا روبه‌رو شد: " + error.Message;
                }
            }, "mv2-danger"));

            actions.AppendChild(Button("انصراف", () => _formHost.InnerHtml = "", "mv2-secondary"));
            confirmation.AppendChild(actions);
            _formHost.AppendChild(confirmation);
        }

        private void DeleteItem(KeyType key)
        {
            // Keep Monsajem's native semantics.
            // PartOfTable forwards its Deleted event to Parent, so Delete(key)
            // removes the underlying record and then cleans subset membership.
            _table.Delete(key);
        }

        private static HTMLElement Element(string tag, string cssClass)
        {
            var result = js.Document.CreateElement(tag);
            result.SetAttribute("class", cssClass);
            return result;
        }

        private static HTMLButtonElement Button(string caption, Action action, string cssClass)
        {
            var result = js.Document.CreateElement<HTMLButtonElement>();
            result.Type = "button";
            result.TextContent = caption;
            result.SetAttribute("class", cssClass);
            // The DOM wrapper currently maps OnClick to the non-standard event name
            // "onclick". Register the actual DOM event name directly.
            result.AddEventListener("click", (sender, args) => action(), false);
            return result;
        }

        private static MemberInfo GetDirectMember<TField>(
            Expression<Func<ValueType, TField>> selector)
        {
            Expression body = selector.Body;
            while (body is UnaryExpression unary &&
                   (unary.NodeType == ExpressionType.Convert ||
                    unary.NodeType == ExpressionType.ConvertChecked))
                body = unary.Operand;

            if (body is not MemberExpression member ||
                member.Expression != selector.Parameters[0] ||
                !(member.Member is FieldInfo || member.Member is PropertyInfo))
                throw new ArgumentException(
                    "Field(...) accepts a direct field or property, for example x => x.Name.",
                    nameof(selector));

            return member.Member;
        }

        private static Type GetMemberType(MemberInfo member)
        {
            if (member is FieldInfo field)
                return field.FieldType;
            return ((PropertyInfo)member).PropertyType;
        }

        private static void EnsureWritable(MemberInfo member)
        {
            if (member is FieldInfo field && (field.IsInitOnly || field.IsLiteral))
                throw new ArgumentException($"Field '{member.Name}' is readonly or constant.");

            if (member is PropertyInfo property &&
                (property.SetMethod == null || !property.SetMethod.IsPublic || property.GetIndexParameters().Length != 0))
                throw new ArgumentException(
                    $"Property '{member.Name}' must have a public setter and cannot be an indexer.");
        }

        private static object GetMemberValue(MemberInfo member, object target)
        {
            if (target == null)
                return null;

            if (member is FieldInfo field)
                return field.GetValue(target);

            return ((PropertyInfo)member).GetValue(target);
        }

        private static void SetMemberValue(MemberInfo member, object target, object value)
        {
            if (member is FieldInfo field)
                field.SetValue(target, value);
            else
                ((PropertyInfo)member).SetValue(target, value);
        }
    }
}
