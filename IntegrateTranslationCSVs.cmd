ResxVsCsv --directory ImportPhotosAndVideos\Forms --toresx About.csv
ResxVsCsv --directory ImportPhotosAndVideos\Forms --toresx CultureSelectionForm.csv
ResxVsCsv --directory ImportPhotosAndVideos\Forms --toresx NewMessageBox.csv
ResxVsCsv --directory ImportPhotosAndVideos\Forms --toresx ImportPhotosAndVideosForm.csv
ResxVsCsv --directory ImportPhotosAndVideos\Properties --toresx Resources.csv
cd ImportPhotosAndVideos\Forms
SortResourceKeys
cd ..\Properties
SortResourceKeys
pause
