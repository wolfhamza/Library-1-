using System;
using System.Collections.Generic;
using System.Text;

namespace REVIEW2026_Library1.Entities
{
    internal class Author
    {
        public int AuthorPrimaryKey { get; set; }
        public string AuthorName { get; set; }

        public List<MediaItem> AuthorMediaItemsForeignKeys { get; set; }

        public Author()
        {
            AuthorMediaItemsForeignKeys = new List<MediaItem>();
        }
        public Author(string authorName)
        {
            AuthorName = authorName;
            AuthorMediaItemsForeignKeys = new List<MediaItem>();
        }
        public Author(Author author)
        {
            AuthorName = author.AuthorName;
            AuthorMediaItemsForeignKeys = new List<MediaItem>(author.AuthorMediaItemsForeignKeys);
        }

        public static Author AuthorCreate()
        {
            return new Author();
        }
        public void AuthorAddMediaItem(MediaItem mediaItem)
        {
            //AuthorMediaItems.Add(new MediaItem(mediaItem));
        }
        public void AuthorUpdate()
        {

        }
        public void AuthorDelete()
        {

        }

    }
}
