# KeyValueDatabase relations

## Purpose

The Relation module connects table records through relation fields and keeps those links consistent as records are inserted, updated, deleted, or have their keys changed.

The supported relation shapes include item-to-item, item-to-table, table-to-item, and table-to-table. These cover common one-to-one, one-to-many, and many-to-many structures.

## Define relation fields

A table-side relation field uses PartOfTable<TValue,TKey>. An item-side relation field uses the nested PartOfTable<TValue,TKey>.RelationItem type:

    using Monsajem_Incs.Database.Base;

    public class Parent
    {
        public int Id;
        public string Name;
        public PartOfTable<Child, int> Children;
    }

    public class Child
    {
        public int Id;
        public string Name;
        public PartOfTable<Parent, int>.RelationItem Parent;
    }

The table-side field represents a subset of related rows. The item-side field represents a link to one related record.

## Configure and join a one-to-many relation

Create the two tables first, then describe which field on each record represents the relationship:

    var parentChildren = parentTable.Relation<Child, int>(
        parent => parent.Children,
        info => info.LinkArray = childTable);

    var childParent = childTable.Relation<Parent, int>(
        child => child.Parent,
        info => info.LinkArray = parentTable);

    (childParent, parentChildren).Join();

The Join extension connects the two relation descriptors, builds the field accessors, and registers the table event handlers that maintain the relation.

After both records exist, add the child key to the parent's relation view:

    parentTable.Update(1, parent =>
    {
        parent.Children.Accept(10);
    });

Here parent key 1 and child key 10 must already exist in their respective tables. The relation's event handlers update the corresponding item-side link.

## Relation lifecycle behavior

The relation implementation hooks into table loading, key changes, insert/update events, deletion, and PartOfTable Accept/Ignore events. It uses these hooks to update both directions and to maintain relations when key values change.

Relation metadata exposes options such as IsChild, IsUpdateAble, and ClearRelationOnSendUpdate. Their defaults affect deletion and synchronization behavior. Configure them deliberately for the domain model rather than relying on defaults without tests.

## Important guidance

- Use comparable, stable keys for both related tables.
- Create the relation descriptors after the tables have been constructed and before the application starts modifying related records.
- Join the matching pair of descriptors; a wrong pair of fields can wire unrelated tables together.
- Test insert, update, key change, delete, Accept, Ignore, and reload behavior for every relation shape used by the application.
- Relation code uses dynamic field access and table event callbacks. Avoid modifying relation fields directly outside the table update pipeline.
- The module is more complex than a simple foreign-key property. Review the matching Relation_*.cs implementation when you need specific cascade or child behavior.
