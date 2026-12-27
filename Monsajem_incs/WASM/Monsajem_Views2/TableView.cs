using Monsajem_Incs.Convertors;
using Monsajem_Incs.Database.Base;
using Monsajem_Incs.Serialization;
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
        private sealed class Field
        {
            public string Title;
            public string MemberName;
            public Func<ValueType, object> Read;
            public Action<object, object> Write;
            public Func<string, object> Parse;
            public Func<object, string> Format;
        }

        private readonly Table<ValueType, KeyType> _table;
        private readonly List<Field> _fields = new List<Field>();
        private Func<ValueType, string, bool> _search;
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
            var converter = memberType.GetStringConvertors();

            if (!converter.IsReadableConvertor)
                throw new NotSupportedException(
                    $"Field '{member.Name}' ({memberType.FullName}) has no readable Monsajem string converter. " +
                    "Register a converter or omit this field.");

            EnsureWritable(member);

            var getter = selector.Compile();
            _fields.Add(new Field
            {
                Title = string.IsNullOrWhiteSpace(title) ? member.Name : title,
                MemberName = member.Name,
                Read = value => getter(value),
                Write = (target, value) => SetMemberValue(member, target, value),
                Parse = converter.ConvertorFromString,
                Format = converter.ConvertorToString
            });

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

            var header = Element("div", "mv2-header");
            var heading = Element("h2", "mv2-title");
            heading.TextContent = _title;
            header.AppendChild(heading);

            var controls = Element("div", "mv2-controls");
            var search = js.Document.CreateElement<HTMLInputElement>();
            search.Type = InputElementType.text;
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
                    content.TextContent = raw == null ? "—" : field.Format(raw);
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
                if (raw != null &&
                    field.Format(raw).IndexOf(_query, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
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

            var inputs = new List<(Field Field, HTMLInputElement Input)>();

            foreach (var field in _fields)
            {
                var row = Element("div", "mv2-input-row");
                var label = Element("label", "mv2-input-label");
                label.TextContent = field.Title;

                var input = js.Document.CreateElement<HTMLInputElement>();
                input.Type = InputElementType.text;
                input.SetAttribute("class", "mv2-input");
                input.Placeholder = field.Title;

                if (editing)
                {
                    var raw = field.Read(oldValue);
                    input.NodeValue = raw == null ? "" : field.Format(raw);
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
                            object copy = old.Serialize().Deserialize(old);
                            ApplyInputs(copy, inputs);
                            return (ValueType)copy;
                        });
                    }
                    else
                    {
                        _table.Insert(value =>
                        {
                            object created = value;
                            ApplyInputs(created, inputs);
                            return (ValueType)created;
                        });
                    }

                    _formHost.InnerHtml = "";
                    _messageHost.TextContent = editing ? "تغییرات ذخیره شد." : "مورد جدید ثبت شد.";
                    RefreshList();
                }
                catch (Exception error)
                {
                    _messageHost.TextContent = "ذخیره انجام نشد: " + error.Message;
                }
            }, "mv2-primary"));

            actions.AppendChild(Button("انصراف", () => _formHost.InnerHtml = "", "mv2-secondary"));
            form.AppendChild(actions);
            _formHost.AppendChild(form);
        }

        private static void ApplyInputs(
            object target,
            List<(Field Field, HTMLInputElement Input)> inputs)
        {
            foreach (var item in inputs)
            {
                var text = item.Input.NodeValue ?? "";
                var value = item.Field.Parse(text);
                item.Field.Write(target, value);
            }
        }

        private void ConfirmDelete(KeyType key)
        {
            _messageHost.TextContent = "";
            _formHost.InnerHtml = "";

            var confirmation = Element("div", "mv2-confirm");
            var text = Element("span", "mv2-confirm-text");
            text.TextContent = "این مورد حذف شود؟";
            confirmation.AppendChild(text);

            var actions = Element("div", "mv2-actions");
            actions.AppendChild(Button("بله، حذف شود", () =>
            {
                try
                {
                    _table.Delete(key);
                    _formHost.InnerHtml = "";
                    _messageHost.TextContent = "مورد حذف شد.";
                    RefreshList();
                }
                catch (Exception error)
                {
                    _messageHost.TextContent = "حذف انجام نشد: " + error.Message;
                }
            }, "mv2-danger"));

            actions.AppendChild(Button("انصراف", () => _formHost.InnerHtml = "", "mv2-secondary"));
            confirmation.AppendChild(actions);
            _formHost.AppendChild(confirmation);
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
            result.OnClick += (sender, args) => action();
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
            if (member is FieldInfo field && field.IsInitOnly)
                throw new ArgumentException($"Field '{member.Name}' is readonly.");

            if (member is PropertyInfo property &&
                (property.SetMethod == null || !property.SetMethod.IsPublic || property.GetIndexParameters().Length != 0))
                throw new ArgumentException(
                    $"Property '{member.Name}' must have a public setter and cannot be an indexer.");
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
