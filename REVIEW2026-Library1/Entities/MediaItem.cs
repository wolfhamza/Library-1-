using System;
using System.Collections.Generic;
using System.Text;

namespace REVIEW2026_Library1.Entities
{
    internal class MediaItem
    {
        public int MediaItemID { get; set; }
        public string MediaItemTitle { get; set; }
        public DateTime MediaItemPublishYear { get; set; }
        public Author MediaItemAuthor  { get; set; }
        public bool MediaItemIsAvailable { get; set; }

        public MediaItem() 
        {
            MediaItemID = 0;
            MediaItemTitle = string.Empty;
            MediaItemPublishYear = DateTime.Now;
            MediaItemAuthor = new Author();
            MediaItemIsAvailable = true;
        }
        public MediaItem(string mediaItemTitle,Author mediaItemAuthor, bool mediaItemIsAvailable) 
        {
            MediaItemID = 0;
            MediaItemTitle = mediaItemTitle;
            MediaItemPublishYear = DateTime.Now;
            MediaItemAuthor = new Author(mediaItemAuthor);
            MediaItemIsAvailable = mediaItemIsAvailable;
        }
        public MediaItem(MediaItem mediaItem) 
        {
            MediaItemID = mediaItem.MediaItemID;
            MediaItemTitle = mediaItem.MediaItemTitle;
            MediaItemPublishYear = mediaItem.MediaItemPublishYear;
            MediaItemAuthor = new Author(mediaItem.MediaItemAuthor);
            MediaItemIsAvailable = mediaItem.MediaItemIsAvailable;
        }

        public static MediaItem MediaItemCreate()
        {
            Console.WriteLine("Create MediaItem from MediaItem Class");
            return new MediaItem(); 
        }

        public virtual void MediaItemEdit()
        {
            Console.WriteLine("Edit from MediaItem Class");
        }
        public virtual void MediaItemDelete() 
        {
            Console.WriteLine("Delete from MediaItem Class");
        }
    }
}
