# Value-type ViewItemMaker and EditItemMaker

## Purpose

This module creates browser elements for a .NET value type by mapping its fields to members of a view class. It uses reflection to match names and ConvertorToString to convert values to/from the DOM.

It is the low-level view layer. Database-specific behavior such as saving a record is handled in the sibling Maker/Databases module.

## Create a display view

A display view class must have a parameterless constructor and a Main HTMLElement field. Add fields whose names match the value members:

    public class Person
    {
        public string Name;
        public int Age;
    }

    public class PersonView
    {
        public HTMLDivElement Main;
        public HTMLSpanElement Name;
        public HTMLSpanElement Age;
    }

Create and register a maker:

    var maker = new ViewItemMaker<Person, PersonView>();
    maker.SetAsDefault();

    HTMLElement element = ViewItemMaker<Person>.Default
        .MakeHtmlView(new Person { Name = "Ada", Age = 36 });

The default mapper fills the matching DOM element's TextContent. For custom rendering, assign the maker's FillView action or provide a custom GetMain function.

## Create an edit view

The edit view has matching input elements, a Main element, and a Done button:

    public class PersonEdit
    {
        public HTMLDivElement Main;
        public HTMLInputElement Name;
        public HTMLInputElement Age;
        public HTMLButtonElement Done;
    }

EditItemMaker<Person, PersonEdit> builds the initial form values and converts input strings back to the corresponding field types when Done is clicked. The completed values are returned to the callback that created the edit view.

## Mapping rules

- The mapper discovers fields by name. Matching is case-sensitive for data/view field mapping.
- Display elements receive TextContent.
- Edit elements use the DOM Value property.
- A field is automatically mapped only when ConvertorToString reports a readable converter.
- The edit maker clones the old object through the library serializer before applying input values.

## Custom types and guidance

Register a converter for custom value types before creating the maker. Use FillView / FillViewByValue and MakeValueFromView to customize how a field is rendered or reconstructed.

The maker uses reflection and expects a browser DOM environment. It does not validate domain rules; validate the reconstructed value before saving it.
