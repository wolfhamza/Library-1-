using System;
using System.Collections.Generic;
using System.Text;

namespace REVIEW2026_Library1.Entities
{
    internal class Author
    {
        public int AuthorID { get; set; }
        public string AuthorName { get; set; }

        public List<MediaItem> AuthorMediaItems { get; set; }

        public Author()
        {
            AuthorID = 0;
            AuthorName = string.Empty;
            AuthorMediaItems = new List<MediaItem>();
        }
        public Author(string authorName)
        {
            AuthorID = 0;
            AuthorName = authorName;
            AuthorMediaItems = new List<MediaItem>();
        }
        public Author(Author author)
        {
            AuthorID = author.AuthorID;
            AuthorName = author.AuthorName;
            AuthorMediaItems = new List<MediaItem>(author.AuthorMediaItems);
        }

        public static Author AuthorCreate()
        {
            return new Author();
        }
        public void AuthorAddMediaItem(MediaItem mediaItem)
        {
            AuthorMediaItems.Add(new MediaItem(mediaItem));
        }
        public void AuthorUpdate()
        {

        }
        public void AuthorDelete()
        {

        }

    }
}
