using System;
using Xunit;
using Tbp.DataAccess.Entities.Tables;
using Tbp.DataAccess.Entities;

namespace TbpDataAccess.Tests
{
    public class TableTests
    {
        [Fact]
        public void BookTable_InsertGetUpdateDelete_WorksCorrectly()
        {
            var table = new BookTable();
            var entity = new BookEntity { Id = 1, Name = "Genesis" };
            Assert.True(table.Insert(entity));
            Assert.True(table.Exists(1));
            var fetched = table.GetById(1);
            Assert.Equal("Genesis", fetched.Name);
            entity.Name = "Exodus";
            Assert.True(table.Update(entity));
            Assert.Equal("Exodus", table.GetById(1).Name);
            Assert.True(table.Delete(1));
            Assert.False(table.Exists(1));
        }

        [Fact]
        public void ChapterTable_GetByNumberAndLoadChaptersForBook_WorksCorrectly()
        {
            var table = new ChapterTable();
            var entity = new ChapterEntity { Id = 1, BookId = 2, Number = 1 };
            table.Insert(entity);
            Assert.Equal(entity, table.GetByNumber(2, 1));
            var chapters = table.LoadChaptersForBook(2);
            Assert.Single(chapters);
            Assert.Equal(entity, chapters[0]);
        }

        [Fact]
        public void VerseTable_GetByNumberAndLoadVersesForChapter_WorksCorrectly()
        {
            var table = new VerseTable();
            var entity = new VerseEntity { Id = 1, ChapterId = 2, Number = 3 };
            table.Insert(entity);
            Assert.Equal(entity, table.GetByNumber(2, 3));
            var verses = table.LoadVersesForChapter(2);
            Assert.Single(verses);
            Assert.Equal(entity, verses[0]);
        }

        [Fact]
        public void TranslationTable_InsertAndGetAll_WorksCorrectly()
        {
            var table = new TranslationTable();
            var entity = new TranslationEntity { Id = 1, Name = "KJV" };
            table.Insert(entity);
            var all = table.GetAll();
            Assert.Single(all);
            Assert.Equal("KJV", all[0].Name);
        }
    }
}