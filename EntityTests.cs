using System;
using Xunit;
using Tbp.DataAccess.Entities;

namespace TbpDataAccess.Tests
{
    public class EntityTests
    {
        [Fact]
        public void BookEntity_PropertySettersAndCopyFrom_WorksCorrectly()
        {
            var entity = new BookEntity
            {
                Author = "Author",
                Abbreviation = "Abbr",
                Description = "Desc",
                Name = "Genesis",
                OrdinalIndex = 1,
                OriginalName = "Bereshit",
                TestamentId = 1,
                TestamentOrdinalIndex = 1
            };

            var copy = new BookEntity();
            copy.CopyFrom(entity);

            Assert.Equal(entity.Author, copy.Author);
            Assert.Equal(entity.Abbreviation, copy.Abbreviation);
            Assert.Equal(entity.Description, copy.Description);
            Assert.Equal(entity.Name, copy.Name);
            Assert.Equal(entity.OrdinalIndex, copy.OrdinalIndex);
            Assert.Equal(entity.OriginalName, copy.OriginalName);
            Assert.Equal(entity.TestamentId, copy.TestamentId);
            Assert.Equal(entity.TestamentOrdinalIndex, copy.TestamentOrdinalIndex);
        }

        [Fact]
        public void ChapterEntity_PropertySettersAndCopyFrom_WorksCorrectly()
        {
            var entity = new ChapterEntity
            {
                BookId = 2,
                Description = "Desc",
                Number = 3
            };
            var copy = new ChapterEntity();
            copy.CopyFrom(entity);
            Assert.Equal(entity.BookId, copy.BookId);
            Assert.Equal(entity.Description, copy.Description);
            Assert.Equal(entity.Number, copy.Number);
        }

        [Fact]
        public void VerseEntity_PropertySettersAndCopyFrom_WorksCorrectly()
        {
            var entity = new VerseEntity
            {
                ChapterId = 4,
                RedLetter = true,
                Number = 5
            };
            var copy = new VerseEntity();
            copy.CopyFrom(entity);
            Assert.Equal(entity.ChapterId, copy.ChapterId);
            Assert.Equal(entity.RedLetter, copy.RedLetter);
            Assert.Equal(entity.Number, copy.Number);
        }

        [Fact]
        public void TranslationEntity_PropertySettersAndCopyFrom_WorksCorrectly()
        {
            var entity = new TranslationEntity
            {
                Abbreviation = "KJV",
                Description = "King James Version",
                Name = "KJV",
                PrimaryAuthor = "James I",
                Source = "England"
            };
            var copy = new TranslationEntity();
            copy.CopyFrom(entity);
            Assert.Equal(entity.Abbreviation, copy.Abbreviation);
            Assert.Equal(entity.Description, copy.Description);
            Assert.Equal(entity.Name, copy.Name);
            Assert.Equal(entity.PrimaryAuthor, copy.PrimaryAuthor);
            Assert.Equal(entity.Source, copy.Source);
        }

        [Fact]
        public void CommentaryEntity_PropertySettersAndCopyFrom_WorksCorrectly()
        {
            var entity = new CommentaryEntity
            {
                Author = "John",
                EstimatedYear = 1999,
                Name = "Commentary",
                Source = "Book"
            };
            var copy = new CommentaryEntity();
            copy.CopyFrom(entity);
            Assert.Equal(entity.Author, copy.Author);
            Assert.Equal(entity.EstimatedYear, copy.EstimatedYear);
            Assert.Equal(entity.Name, copy.Name);
            Assert.Equal(entity.Source, copy.Source);
        }
    }
}