using System;
using System.Collections.Generic;
using System.IO;

namespace R1_T10_File_Grejder_v000
{
    class R1_T10_File_Grejder_v000
    {
        // public string sFold_Name_PROBA = "Proba_001";
        static void Main(string[] args)
        {
            Main_GPT_001();
            // FileSystem_Primer_Folder_Tekuci_i_Nov();
            // FileSystem_Primer_000_Putanja_Unos();
        }
        static void Main_GPT_001()
        {
            FileInfo newestFile = null;
            DateTime today = DateTime.Today;
            long maxSizeBytes = 5 * 1024; // 5 KB

            // Ограничавамо претрагу на корисничке фасцикле
            string[] roots = { Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), GetDownloadsFolder(), GetVisualStudioRepos() };

            foreach (string root in roots)
            {
                if (Directory.Exists(root))
                {
                    SearchDirectory(root, ref newestFile, today, maxSizeBytes);
                }
            }

            if (newestFile != null)
            {
                Console.WriteLine("Pronadjena datoteka:");
                Console.WriteLine($"Putanja: {newestFile.FullName}");
                Console.WriteLine($"Kreirana: {newestFile.CreationTime}");
                Console.WriteLine($"Velicina: {newestFile.Length} bytes");
            }
            else
            {
                Console.WriteLine("Nije pronadjena odgovarajuca .txt datoteka.");
            }
            Console.ReadKey();
        }


        static void SearchDirectory(string path, ref FileInfo newestFile, DateTime today, long maxSizeBytes)
        {
            try
            {
                foreach (string file in Directory.GetFiles(path, "*.cs"))
                {
                    FileInfo fi = new FileInfo(file);

                    bool createdToday = fi.CreationTime.Date == today;
                    bool smallEnough = fi.Length <= maxSizeBytes;

                    if (createdToday && smallEnough)
                    {
                        if (newestFile == null ||
                            fi.CreationTime > newestFile.CreationTime)
                        {
                            newestFile = fi;
                        }
                    }
                }

                foreach (string dir in Directory.GetDirectories(path))
                {
                    SearchDirectory(dir, ref newestFile, today, maxSizeBytes);
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (PathTooLongException) { }
        }

        // -------------------------------
        // Специјалне фасцикле
        // -------------------------------

        static string GetDownloadsFolder()
        {
            // Downloads није директно у SpecialFolder enum-у
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads");
        }

        static string GetVisualStudioRepos()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "source", "repos");
        }

        // ****************************

        static void Main_GPT_000()
        {
            FileInfo newestFile = null;

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (!drive.IsReady)
                    continue;
                try
                {
                    SearchDirectory(drive.RootDirectory.FullName, ref newestFile);
                }
                catch
                {
                    // Игноришемо грешке на нивоу диска
                }
            }

            if (newestFile != null)
            {
                Console.WriteLine("Најновија .txt датотека:");
                Console.WriteLine($"Путања: {newestFile.FullName}");
                Console.WriteLine($"Датум измене: {newestFile.LastWriteTime}");
            }
            else
            {
                Console.WriteLine("Није пронађена ниједна .txt датотека.");
            }

            Console.ReadKey();
        }
        static void SearchDirectory(string path, ref FileInfo newestFile)
        {
            try
            {
                // Пронађи .txt фајлове у тренутној фасцикли
                foreach (string file in Directory.GetFiles(path, "*.txt"))
                {
                    FileInfo fi = new FileInfo(file);

                    if (newestFile == null || fi.LastWriteTime > newestFile.LastWriteTime)
                    {
                        newestFile = fi;
                    }
                }

                // Рекурзивно обиђи подфасцикле
                foreach (string dir in Directory.GetDirectories(path))
                {
                    SearchDirectory(dir, ref newestFile);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Нема приступа – прескочи
            }
            catch (PathTooLongException)
            {
                // Предугачка путања – прескочи
            }
        }

        // **************************
        static void FileSystem_Primer_Folder_Tekuci_i_Nov()
        {
            Console.WriteLine("File System primer:");

            // FileSystem_Primer_000_Putanja_Unos();
            string sFold_Curr = FileSystem_Fold_Curr();     // Tekuci folder
            Console.WriteLine(sFold_Curr);

            string sFold_Name_Proba = "Proba_001";
            FileSystem_Fold_Create(sFold_Name_Proba);
            DirectoryInfo Fold_Info = Directory.GetParent(sFold_Name_Proba);
            string sFold_Name_Proba_Putanja = Fold_Info.FullName.ToString();

            FileSystem_Fold_Curr_Predji_na(sFold_Name_Proba);
            Console.WriteLine(FileSystem_Fold_Curr());

            FileSystem_Fold_Curr_Predji_na(sFold_Name_Proba_Putanja);
            Console.WriteLine(FileSystem_Fold_Curr());

            Console.ReadKey();
        }

        static string FileSystem_Fold_Curr() { return Directory.GetCurrentDirectory(); }

        static void FileSystem_Fold_Create (string sPutanja)  { Directory.CreateDirectory(sPutanja); }
        static void FileSystem_Fold_Curr_Predji_na(string sPutanja) 
        {
            if (Directory.Exists(sPutanja))
                Directory.SetCurrentDirectory(sPutanja); 
        }

        // **************************


        // **************************
        static void FileSystem_Primer_000_Putanja_Unos()
        {
            // Console.WriteLine("Unesite putanju: ");
            // string sPutanja = Console.ReadLine();
            string sPutanja = @"C:\Users\Bingo\source\repos\R1_T10_File_Grejder_v000";

            FileSystem_Primer_000_Putanja_Postoji(sPutanja);    // Kasnije ovu liniju zakomentarisi

            bool bPutanja_Folder_Postoji = Directory.Exists(sPutanja);
            if (bPutanja_Folder_Postoji) FileSystem_Primer_000_Putanja_Pronadji_sve(sPutanja);
        }
        static void FileSystem_Primer_000_Putanja_Postoji(string sPutanja)
        {
            if (Directory.Exists(sPutanja)) Console.WriteLine("Postoji folder {0}.", sPutanja);
            else Console.WriteLine("Ne postoji folder {0}.", sPutanja);

            if (File.Exists(sPutanja)) Console.WriteLine("Postoji fajl {0}.", sPutanja);
            else Console.WriteLine("Ne postoji fajl {0}.", sPutanja);
        }
        static void FileSystem_Primer_000_Putanja_Pronadji_sve(string sPutanja)
        {
            Console.WriteLine("Folderi:");
            Ispisi(Directory.EnumerateDirectories(sPutanja, "*.*", SearchOption.AllDirectories));

            Console.WriteLine("Fajlovi:");
            Ispisi(Directory.EnumerateFiles(sPutanja, "*.*", SearchOption.AllDirectories));

            Console.WriteLine("Fajlovi *.cs:");
            Ispisi(Directory.EnumerateFiles(sPutanja, "*.cs", SearchOption.AllDirectories));

            Console.WriteLine("Fajlovi *.txt:");
            Ispisi(Directory.EnumerateFiles(sPutanja, "*.txt", SearchOption.AllDirectories));

            Console.WriteLine("Fajlovi *.exe:");
            Ispisi(Directory.EnumerateFiles(sPutanja, "*.exe", SearchOption.AllDirectories));

            // Console.WriteLine("Sve zajedno:");
            // Ispisi(Directory.EnumerateFileSystemEntries(sPutanja, "*.*", SearchOption.AllDirectories));
        }
        static void Ispisi(IEnumerable<string> spisak)
        {
            foreach (string ime in spisak)  Console.WriteLine(ime);
            Console.WriteLine("Pritisnite Enter za nastavak");
            string pauza = Console.ReadLine();
        }
    }
}

// R1_T10_File_01_FileSystem kurs: https://petlja.org/sr-Latn-RS/kurs/17862/42/
