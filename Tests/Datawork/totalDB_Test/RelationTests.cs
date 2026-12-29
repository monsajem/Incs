using System.Linq;
using Monsajem_Incs.Database.Base;

namespace totalDB_Test;

internal static class RelationTests
{
    public static void OneToMany()
    {
        var people = DbFactory.Create<Person, string>(person => person.Id);
        var books = DbFactory.Create<Book, string>(book => book.Id);
        people.Insert(new[] { new Person { Id = "p1" }, new Person { Id = "p2" } });
        books.Insert(new[] { new Book { Id = "b1" }, new Book { Id = "b2" } });

        var bookPerson = books.Relation(book => book.Person, config => config.IsChild = true);
        var personBooks = people.Relation(person => person.Books);
        (bookPerson, personBooks).Join();

        books.Update("b1", book =>
        {
            var relation = book.Person;
            relation.Value = people.GetItem("p1").Value;
            book.Person = relation;
        });

        Check.SequenceEqual(new[] { "b1" },
            people.GetItem("p1").Value.Books.Select(item => item.Value.Id));
        Check.Equal("p1", books.GetItem("b1").Value.Person.Value.Id);

        books.Update("b1", book =>
        {
            var relation = book.Person;
            relation.Value = people.GetItem("p2").Value;
            book.Person = relation;
        });

        Check.Equal(0, people.GetItem("p1").Value.Books.Length);
        Check.SequenceEqual(new[] { "b1" },
            people.GetItem("p2").Value.Books.Select(item => item.Value.Id));

        // Deleting the child removes its membership from the parent's view but
        // does not delete the parent record.
        books.Delete("b1");
        Check.True(people.IsExist("p2"));
        Check.Equal(0, people.GetItem("p2").Value.Books.Length);
    }

    public static void OneToOne()
    {
        var people = DbFactory.Create<Person, string>(person => person.Id);
        var badges = DbFactory.Create<Badge, string>(badge => badge.Id);
        people.Insert(new[] { new Person { Id = "employee-1" } });
        badges.Insert(new[] { new Badge { Id = "badge-1" } });

        var personBadge = people.Relation(person => person.Badge, config => config.IsChild = true);
        var badgePerson = badges.Relation(badge => badge.Employee, config => config.IsChild = true);
        // The 1:1 Join tuple starts with the relation item owned by the second
        // table, followed by the reciprocal item owned by the first table.
        (badgePerson, personBadge).Join();

        people.Update("employee-1", person =>
        {
            var relation = person.Badge;
            relation.Value = badges.GetItem("badge-1").Value;
            person.Badge = relation;
        });

        Check.Equal("badge-1", people.GetItem("employee-1").Value.Badge.Value.Id);
        Check.Equal("employee-1", badges.GetItem("badge-1").Value.Employee.Value.Id);

        // A primary-key rename on one side must propagate through the 1:1 link.
        people.Update("employee-1", person => person.Id = "employee-2");
        Check.Equal("employee-2", badges.GetItem("badge-1").Value.Employee.Value.Id);
    }

    public static void ManyToMany()
    {
        var people = DbFactory.Create<Person, string>(person => person.Id);
        var tags = DbFactory.Create<Tag, string>(tag => tag.Id);
        people.Insert(new[] { new Person { Id = "p1" }, new Person { Id = "p2" } });
        tags.Insert(new[] { new Tag { Id = "t1" }, new Tag { Id = "t2" } });

        var personTags = people.Relation(person => person.Tags);
        var tagPeople = tags.Relation(tag => tag.People);
        (personTags, tagPeople).Join();

        people.GetItem("p1").Value.Tags.Accept("t1");
        people.GetItem("p1").Value.Tags.Accept("t2");

        Check.SequenceEqual(new[] { "t1", "t2" },
            people.GetItem("p1").Value.Tags.KeysInfo.Keys.ToArray());
        Check.SequenceEqual(new[] { "p1" },
            tags.GetItem("t1").Value.People.KeysInfo.Keys.ToArray());

        people.GetItem("p1").Value.Tags.Ignore("t1");
        Check.False(tags.GetItem("t1").Value.People.IsExist("p1"));
        Check.True(tags.IsExist("t1"), "Ignoring a many-to-many link must not delete the tag.");
    }
}
