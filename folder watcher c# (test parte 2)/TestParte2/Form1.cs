using System;
using System.Windows.Forms;
using System.IO;
using Spire.Xls;


namespace TestParte2
{
    public partial class Form1 : Form
    {
        private FolderBrowserDialog filedialog;
        private string strDocuments = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        private Workbook masterBook;
        string outputDirectory; 
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            strDocuments = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);             
            outputDirectory = strDocuments + "\\output-watcher";
            tbMonitorPath.Text = strDocuments;
            fileWatcher.Path = tbMonitorPath.Text;
            lblTargetFolder.Text = outputDirectory;
        }

        private void BtnMonitoringPath_Click(object sender, EventArgs e)
        {
            filedialog = new FolderBrowserDialog();
            filedialog.RootFolder = Environment.SpecialFolder.MyComputer;
            DialogResult result = filedialog.ShowDialog();
            if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(filedialog.SelectedPath))
            {
                fileWatcher.Path = filedialog.SelectedPath;
                tbMonitorPath.Text = filedialog.SelectedPath;
            }
                
        }
        private void fileWatcher_Created(object sender, FileSystemEventArgs e)
        {
            string processedDirectory = strDocuments + "\\output-watcher\\processed";
            string notApplicableDirectory = strDocuments + "\\output-watcher\\not applicable";
            string masterWorkbookDirectory = outputDirectory + "\\master-workbook";
            string masterWorkbookFile = masterWorkbookDirectory + "\\master.xlsx";           
            masterBook = new Workbook();
            masterBook.Version = ExcelVersion.Version2010;
            masterBook.Worksheets.Clear();
            try
            {
             
                //create work directories
              DirectoryInfo di = Directory.CreateDirectory(outputDirectory);
              di = Directory.CreateDirectory(processedDirectory);
              di = Directory.CreateDirectory(notApplicableDirectory);
              di = Directory.CreateDirectory(masterWorkbookDirectory);

                bool masterBookExist = File.Exists(masterWorkbookFile);
                if (!masterBookExist)//if master workbook not exist then create
                {
                    masterBook.SaveToFile(masterWorkbookFile, ExcelVersion.Version2010);
                }
                 //load master book 
              masterBook.LoadFromFile(masterWorkbookFile);
               //get all files just added to monitor folder
              string[] files = Directory.GetFiles(tbMonitorPath.Text);
              foreach (var aFile in files) 
              {
                string fileName = Path.GetFileName(aFile);
                string fileExtension = Path.GetExtension(aFile);
                string fileDestination = "";
                string processedFile = processedDirectory + "\\" + fileName;
                string notAppFile = notApplicableDirectory + "\\" + fileName;
               
                    // validate if is an excel file
                    if (fileExtension.Equals(".xlsx") ||
                        fileExtension.Equals(".xls") ||
                        fileExtension.Equals(".xlsm") ||
                        fileExtension.Equals(".xlsb"))
                    {// process excel files
                        bool processedExists = File.Exists(processedFile);
                        fileDestination = processedDirectory + "\\" + fileName;
                        Workbook tempbook = new Workbook();
                        tempbook.LoadFromFile(aFile);
                        foreach (Worksheet sheet in tempbook.Worksheets)
                        {//add every sheet in tempbook to masterbook
                            masterBook.Worksheets.AddCopy(sheet);
                        }
                        masterBook.SaveToFile(masterWorkbookFile, ExcelVersion.Version2010);
                        if (!processedExists)
                        {//file not exists in processed directory
                            System.IO.File.Move(aFile, fileDestination);
                        }
                        else
                        {//replace file in case user duplicate it
                            File.Replace(aFile, fileDestination, fileDestination+"_duplicated");
                        }
                    }
                    else
                    {//process not excel files
                        fileDestination = notApplicableDirectory + "\\" + fileName;
                        bool notAppExist = File.Exists(notAppFile);
                        if (!notAppExist)
                        {//file not exists in not applicable directory
                            File.Move(aFile, fileDestination);
                        }
                        else
                        {//replace not excel file if user duplicate it
                            File.Replace(aFile, fileDestination,null);
                        }
                        
                    }
                   
              }
                
                }catch (Exception ex)
                 {
                     Console.WriteLine("The process failed: {0}", ex.ToString());
            }
            
        }

    }
}
