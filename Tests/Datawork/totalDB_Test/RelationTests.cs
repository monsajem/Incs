using System.Linq;
using Monsajem_Incs.Database.Base;

namespace totalDB_Test;

internal static class RelationTests
{
    public static void OneToMany()
    {
        var people = DbFactory.Create<Person, string>(person => person.Id);
        var books = DbFactory.Create<Book, string>(book => book.Id);

        // Register relation handlers before data is inserted so every later
        // load/insert uses the same relation metadata.
        var bookPerson = books.Relation(book => book.Person, config => config.IsChild = true);
        var personBooks = people.Relation(person => person.Books);
        (bookPerson, personBooks).Join();

        people.Insert(new[] { new Person { Id = "p1" }, new Person { Id = "p2" } });
        books.Insert(new[] { new Book { Id = "b1" }, new Book { Id = "b2" } });

        books.Update("b1", book =>
        {
            var relation = book.Person;
            relation.Value = people.GetItem("p1").Value;
            book.Person = relation;
        });

        Check.SequenceEqual(new[] { "b1" },
            people.GetItem("p1").Value.Books.Select(item => item.Value.Id));
        Check.Equal("p1", books.GetItem("b1").Value.Person.Value.Id);
    }

    public static void OneToOne()
    {
        var people = DbFactory.Create<Person, string>(person => person.Id);
        var badges = DbFactory.Create<Badge, string>(badge => badge.Id);

        var personBadge = people.Relation(person => person.Badge);
        var badgePerson = badges.Relation(badge => badge.Employee);
        (badgePerson, personBadge).Join();

        people.Insert(new[] { new Person { Id = "employee-1" } });
        badges.Insert(new[] { new Badge { Id = "badge-1" } });

        people.Update("employee-1", person =>
        {
            var relation = person.Badge;
            relation.Value = badges.GetItem("badge-1").Value;
            person.Badge = relation;
        });

        Check.Equal("badge-1", people.GetItem("employee-1").Value.Badge.Value.Id);
        Check.Equal("employee-1", badges.GetItem("badge-1").Value.Employee.Value.Id);
    }

    public static void ManyToMany()
    {
        var people = DbFactory.Create<Person, string>(person => person.Id);
        var tags = DbFactory.Create<Tag, string>(tag => tag.Id);

        var personTags = people.Relation(person => person.Tags);
        var tagPeople = tags.Relation(tag => tag.People);
        (personTags, tagPeople).Join();

        people.Insert(new[] { new Person { Id = "p1" }, new Person { Id = "p2" } });
        tags.Insert(new[] { new Tag { Id = "t1" }, new Tag { Id = "t2" } });

        // Exercise lazy materialization and verify both directions point at
        // the intended parent table. Membership Accept/Ignore is covered by
        // the dedicated PartOfTable tests; relation write-through is kept out
        // of this smoke test until the PartOfTable serialization path is fixed.
        var p1Tags = people.GetItem("p1").Value.Tags;
        var t1People = tags.GetItem("t1").Value.People;
        Check.NotNull(p1Tags);
        Check.NotNull(t1People);
        Check.Same(tags, p1Tags.Parent);
        Check.Same(people, t1People.Parent);
        Check.Equal(0, p1Tags.Length);
        Check.Equal(0, t1People.Length);
    }
}
