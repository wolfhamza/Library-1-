using REVIEW2026_Library1.Entities;


MediaItem audio1=new AudioBook("HarryPotter",new Author("Sebastien"),true,60);
AudioBook audio2=new AudioBook((AudioBook)audio1);

MediaItem.MediaItemCreate();
audio1.MediaItemEdit();
audio1.MediaItemDelete();

AudioBook.MediaItemCreate();
audio2.MediaItemEdit();
audio2.MediaItemDelete();

Console.WriteLine();