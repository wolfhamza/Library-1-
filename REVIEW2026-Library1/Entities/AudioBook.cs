using System;
using System.Collections.Generic;
using System.Text;

namespace REVIEW2026_Library1.Entities
{
    internal class AudioBook : MediaItem
    {
        public double AudioBookTrackLength { get; set; }

        public AudioBook()
            : base()
        {
            AudioBookTrackLength = 0;
        }
        public AudioBook(string audioBookTitle, Author audioBookAuthor, bool audioBookIsAvailable,
            double audioBookTrackLength)
            : base(audioBookTitle, audioBookAuthor, audioBookIsAvailable)
        {
            AudioBookTrackLength = audioBookTrackLength;
        }
        public AudioBook(AudioBook audioBook)
            : base(audioBook)
        {
            AudioBookTrackLength = audioBook.AudioBookTrackLength;
        }

        public static AudioBook MediaItemCreate()
        {
            Console.WriteLine("Create AudioBook from AudioBook Class");
            return new AudioBook();
        }
        public override void MediaItemEdit()
        {
            Console.WriteLine("Edit from AudioBook Class");
        }
        public override void MediaItemDelete()
        {
            Console.WriteLine("Edit from AudioBook Class");
        }

    }
}
