using Cloud.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Serialization.HybridRow;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Cloud
{
    public partial class Form1 : Form
    {
        // User's Details
        // Read the ID value from app.config
        public static readonly string id =
            System.Configuration.ConfigurationManager.AppSettings["ID"];

        // Read the Name value from app.config
        public static readonly string name =
            System.Configuration.ConfigurationManager.AppSettings["Name"];


        // Azure Connection Details
        // Read the ConnectionSource value from app.config
        public static readonly string ConnectionSource =
            System.Configuration.ConfigurationManager.AppSettings["ConnectionSource"];

        // Read the uri value from app.config
        public static readonly string uri =
            System.Configuration.ConfigurationManager.AppSettings["URI"];

        // Read the PrimaryKey value from app.config
        public static readonly string PrimaryKey =
            System.Configuration.ConfigurationManager.AppSettings["PrimaryKey"];


        private CosmosClient myClient;



        public Form1()
        {
            InitializeComponent();
        }

        private void btn_CreateCosmosClient_Click(object sender, EventArgs e)
        {
            myClient = new CosmosClient(uri, PrimaryKey);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox_ID.Text = id; // Present the ID
            textBox_Name.Text = name; // Present the Name
            textBox_ConnectionSource.Text = ConnectionSource; // Present the Connection Source

            textBox_URI.Text = uri; // Present the uri
            textBox_PrimaryKey.Text = PrimaryKey;// Present the Primary Key
        }




        // Matala 4
        private async void btn_CreateinCloud_Click(object sender, EventArgs e)
        {
            // Read the information from the screen
            string dbToCreate = textBox_DBtoCreate.Text;
            string tableToCreate = textBox_TableToCreate.Text;

            await createDatabaseAndTablesInCloud(dbToCreate, tableToCreate);
        }

        private async Task createDatabaseAndTablesInCloud(string dbToCreate, string tableToCreate)
        {
            // Stage1: DB Creation

            DatabaseResponse dbResult =
               await myClient.CreateDatabaseIfNotExistsAsync(dbToCreate);

            System.Net.HttpStatusCode stsCodeFromDBcreation = dbResult.StatusCode;

            if (stsCodeFromDBcreation == System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("The database ' " + dbToCreate + " ' was created!",
                                "Successfull DB Creation",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else if (stsCodeFromDBcreation == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("The database ' " + dbToCreate + " ' already exists!",
                                "DB already Exists",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The database ' " + dbToCreate + " ' was not created, we got " + stsCodeFromDBcreation,
                                "Failure in DB creation",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
                return;
            }

            // Stage2: Table Creation
            if (string.IsNullOrWhiteSpace(tableToCreate)) return;
            Database dbObj = dbResult.Database;

            ContainerResponse containerResponse =
                await dbObj.CreateContainerIfNotExistsAsync(tableToCreate, "/id");

            System.Net.HttpStatusCode stsCodeFromContainerCreation = containerResponse.StatusCode;

            if (stsCodeFromContainerCreation == System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("The Table ' " + tableToCreate + " ' was created!",
                                "Successfull DB Creation",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else if (stsCodeFromDBcreation == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("The Table ' " + tableToCreate + " ' already exists!",
                                "Table already Exists",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The Table ' " + tableToCreate + " ' was not created, we got " + stsCodeFromContainerCreation,
                                "Failure in Table creation",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
                return;
            }


        }




        // Matala 5
        private async void btn_NumOfDBs_Click(object sender, EventArgs e)
        {
            int result = await CountDBsInCloud();
            textBox_NumOfDBs.Text = result.ToString();
        }

        private async Task<int> CountDBsInCloud()
        {
            int numOfDBs = 0;

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    numOfDBs++;
                }
            }

            return numOfDBs;
        }




        // Matala 6
        private async void btn_Targil6_Click(object sender, EventArgs e)
        {
            string userPrefix = textBox_Targil6.Text; // Read the information from the user
            comboBox_Targil6.DataSource = await GetDBsForTargil6(userPrefix);
        }

        private async Task<List<string>> GetDBsForTargil6(string userPrefix)
        {
            List<string> dbNames = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    if (currentDB.Id.StartsWith(userPrefix))
                        dbNames.Add(currentDB.Id);
                }
            }

            if (dbNames.Count == 0) dbNames.Add("There is no such BD");
            return dbNames;
        }




        // Not task - show in combo box all DBs names in cloud
        private async void button_getDBsFromCloud_Click(object sender, EventArgs e)
        {
            comboBox_DBsFromCloud.DataSource = await getDBsAllFromCloud();
        }

        private async Task<List<string>> getDBsAllFromCloud()
        {
            List<string> dbNames = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    dbNames.Add(currentDB.Id);
                }
            }

            if (dbNames.Count == 0) dbNames.Add("There is no such BD");
            return dbNames;
        }




        // Not task - show in combo box all Tables names in cloud
        private async void btn_getTablesFromCloud_Click(object sender, EventArgs e)
        {
            comboBox_TablesFromCloud.DataSource = await getAllTablesFromCloud();
        }

        private async Task<List<string>> getAllTablesFromCloud()
        {
            List<string> result = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            result.Add("DB: " + currentDB.Id + " - " + currentTable.Id);
                        }
                    }
                }
            }
            if (result.Count == 0) result.Add("No Tables....");
            return result;
        }




        // Task 7
        private async void btn_NumOfTables_Click(object sender, EventArgs e)
        {
            int numOfTables = await countNumOfTables();
            textBox_NumOfTables.Text = numOfTables.ToString();
        }

        private async Task<int> countNumOfTables()
        {
            int numOfTables = 0;

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            numOfTables++;
                        }
                    }
                }
            }
            return numOfTables;
        }




        // Task 8 
        private async void btn_GetTablesLongerThanX_Click(object sender, EventArgs e)
        {
            string userNumAsStr = textBox_UserNum.Text;
            comboBox_TablesWithNamesLongerThanX.DataSource = await getTablesWithLongerThanX(userNumAsStr);
        }

        private async Task<List<string>> getTablesWithLongerThanX(string userNumAsStr)
        {
            List<string> results = new List<string>();
            int len = Convert.ToInt32(userNumAsStr);
           
            FeedIterator<DatabaseProperties> dbIterator = 
                myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = 
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            if (currentTable.Id.Length > len)
                                results.Add("DB: " + currentDB.Id + " - " + currentTable.Id);
                        }
                    }
                }
            }
            if (results.Count == 0) results.Add("No Tables.....");
            return results;
        }




        // Not Matala
        private async void btn_311224_Click(object sender, EventArgs e)
        {
            string userStr = textBox_311224.Text;
            comboBox_311224.DataSource = await getDBsWithEvenLenWithTablesStartWithInputStr(userStr);
        }

        private async Task<List<string>> getDBsWithEvenLenWithTablesStartWithInputStr(string userStr)
        {
            List<string> results = new List<string>();
            bool skipDB = false;

            FeedIterator<DatabaseProperties> dbIterator = 
                myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    // אם אורך שם מסד הנתונים הינו אי זוגי - המשך למסד הנתונים הבא
                    if (currentDB.Id.Length % 2 != 0) continue;

                    // if the code came here then we are starting a new DB investigation
                    Database dbObj = myClient.GetDatabase(currentDB.Id);
                    skipDB = false;

                    FeedIterator<ContainerProperties> tableIterator = 
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults && !skipDB)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            if (currentTable.Id.StartsWith(userStr))
                            {
                                results.Add(currentDB.Id);
                                skipDB = true; // this to exit while
                                break; // this to exit foreach
                            }
                        }
                    }
                }
            }
            if (results.Count == 0) results.Add("No Databases.....");
            return results;
        }




        // Mtala 11 I did alone
        private async void btn_mtala11_Click(object sender, EventArgs e)
        {
            comboBox_mtala11.DataSource = await getDBsNameOddLenWith3TablesOrNoneTables();
        }

        private async Task<List<string>> getDBsNameOddLenWith3TablesOrNoneTables()
        {
            List<string> results = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = 
                myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    // אם אורך שם מסד הנתונים הינו זוגי - המשך למסד הנתונים הבא
                    if (currentDB.Id.Length % 2 == 0) continue;

                    // if the code came here then we are starting a new DB investigation
                    Database dbObj = myClient.GetDatabase(currentDB.Id);
                    int countTablesInDB = 0;

                    FeedIterator<ContainerProperties> tableIterator = 
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults && countTablesInDB != 3)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            countTablesInDB++;
                            if (countTablesInDB == 3)
                                break; // this to exit foreach
                        }
                    }
                    if (countTablesInDB == 0 || countTablesInDB == 3) results.Add(currentDB.Id);
                }
            }
            if (results.Count == 0) results.Add("No such DBs exist.....");
            return results;
        }




        // Mtala 12 I did alone
        private async void button_12CountTablesEachDBs_Click(object sender, EventArgs e)
        {
            comboBox_12TablesCountForEachDBs.DataSource = await getAmountOfTablesInEachBDs();
        }

        private async Task<List<string>> getAmountOfTablesInEachBDs()
        {
            List<string> result = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {

                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);
                    int countTables = 0;

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            countTables++;
                        }
                    }
                    result.Add(currentDB.Id + " - " + countTables + " Tables");
                }
            }

            return result;

        }




        // Mtala 12-A I did alone
        private async void btn_DBsWithXTabels_Click(object sender, EventArgs e)
        {
            string userNumAsStr = textBox_12AUserNum.Text;
            textBox_DBsWithXTabeles.Text = await getDBsWithXTabels(userNumAsStr);
        }

        private async Task<string> getDBsWithXTabels(string userNumAsStr)
        {
            int num = Convert.ToInt32(userNumAsStr);
            string result = "";


            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);
                    int countTabelsInDB = 0;

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            countTabelsInDB++;

                        }
                    }
                    if (num == countTabelsInDB) result += currentDB.Id + " ";
                }
            }
            if (result.Length == 0) result = "No DBs with " + num + " Tables";
            return result;
        }




        // Mtala 13 I did alone
        private async void btn_ForMatala13_Click(object sender, EventArgs e)
        {
            string db = textBox_DBForMatala13.Text;
            bool result = await chkIfDatabaseExists(db);
            textBox_ResultForMatala13.Text = Convert.ToString(result);
        }

        private async Task<bool> chkIfDatabaseExists(string db)
        {

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    if (db == currentDB.Id)
                        return true;
                }
            }
            return false;
        }




        // Mtala 14 I did alone
        private async void btn_ForMatala14_Click(object sender, EventArgs e)
        {
            string table = textBox_ForMatala14.Text;
            comboBox_ResultsForMatala14.DataSource = await getDatabasesWithInputTable(table);
        }

        private async Task<List<string>> getDatabasesWithInputTable(string table)
        {
            List<string> results = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    bool dbFound = false;

                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults && !dbFound)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            if (currentTable.Id == table)
                            {
                                results.Add("DB " + currentDB.Id);
                                dbFound = true;
                                break;
                            }
                        }
                    }
                }
            }
            if (results.Count == 0) results.Add("No Databases for " + table);
            return results;
        }




        // Mtala 15 I did alone - Like Mtala 8
        private async void btn_ForMatala15_Click(object sender, EventArgs e)
        {
            string numAsStr = textBox_ForMatala15.Text;
            comboBox_ResultsForMatala15.DataSource = await getDBsForMatala15(numAsStr);
        }

        private async Task<List<string>> getDBsForMatala15(string numAsStr)
        {
            int len = Convert.ToInt32(numAsStr);
            List<string> results = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {

                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            if (currentTable.Id.Length > len)
                                results.Add("DB: " + currentDB.Id + " - " + currentTable.Id);
                        }
                    }
                }
            }
            if (results.Count == 0) results.Add("No Tables.....");
            return results;
        }




        // Not Mtala Data Ex1
        private async void btn_SaveMovieInCloud_Click(object sender, EventArgs e)
        {
            Movie spyKids = new Movie();
            spyKids.id = Guid.NewGuid().ToString(); // Random id

            spyKids.Len = 100;
            spyKids.Name = "Spy Kids";

            spyKids.Actors = new Actor[1];

            Actor myself = new Actor();
            myself.Name = "Bshara";
            myself.Salary = 10000;
            myself.FilmQuantity = 1;

            spyKids.Actors[0] = myself;

            string db = textBox_UserDB.Text;
            string table = textBox_UserTable.Text;

            await saveMovieInCloud(db, table, spyKids);
        }

        private async Task saveMovieInCloud(string db, string table, Movie spyKids)
        {
            DatabaseResponse dbResp = await myClient.CreateDatabaseIfNotExistsAsync(db);

            if (dbResp.StatusCode == System.Net.HttpStatusCode.Created
                ||
                dbResp.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Database dbObj = dbResp.Database;

                ContainerResponse contResp = await dbObj.CreateContainerIfNotExistsAsync(table, "/id");

                if (contResp.StatusCode == System.Net.HttpStatusCode.Created
                    ||
                    contResp.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    Microsoft.Azure.Cosmos.Container container = contResp.Container;
                    await container.CreateItemAsync<Movie>(spyKids);
                }
            }
        }




        // Mtala 16 + 17 + 16 א - - with Teacher
        private async void btn_GetDatabases_Click(object sender, EventArgs e)
        {
            comboBox_BDsFromCloud.DataSource = await getDBsAllFromCloud();
        }

        private async void btn_TablesFromCloud_Click(object sender, EventArgs e)
        {
            string db = comboBox_BDsFromCloud.Text;
            comboBox_AllTablesFromCloud.DataSource = await getTablesOfInputDB(db);
        }

        private async Task<List<string>> getTablesOfInputDB(string db)
        {
            List<string> tablesOfInputDB = new List<string>();


            Database dbObj = myClient.GetDatabase(db);

            FeedIterator<ContainerProperties> tableIterator =
                dbObj.GetContainerQueryIterator<ContainerProperties>();

            while (tableIterator.HasMoreResults)
            {
                foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                    tablesOfInputDB.Add(currentTable.Id);
            }

            if (tablesOfInputDB.Count == 0) tablesOfInputDB.Add("No Tables for DB: " + db);
            return tablesOfInputDB;
        }

        private async void btn_SaveToCloud_Click(object sender, EventArgs e)
        {
            // קורא את הבחירה של הסטודנט
            string selectedActivity = radioButton_Insert.Checked ? "Insert" :
                                      radioButton_Replace.Checked ? "Replace" :
                                      "Delete";

            //*** Student *** / 

            // Read user choice from screen
            string userDB = comboBox_BDsFromCloud.Text;
            string userTable = comboBox_AllTablesFromCloud.Text;

            // קורא את המידע שהכנסנו
            string studentsAsStr = richTextBox_DataToCloud.Text;
            List<Student> students = Student.ConvertStringIntoListOfStudents(studentsAsStr);

            MessageBox.Show("I have read " + students.Count + " objects");

            await performActivityInCloud(selectedActivity, userDB, userTable, students);


            /*** Disk *** /
             
            // Read user choice from screen
            string userDB = comboBox_BDsFromCloud.Text;
            string userTable = comboBox_AllTablesFromCloud.Text;

            string disksAsStr = richTextBox_DataToCloud.Text;
            List<Disk> disks = Disk.ConvertStringIntoListOfDisks(disksAsStr);

            MessageBox.Show("I have read " + disks.Count + " objects");

            //Microsoft.Azure.Cosmos.Container table = myClient.GetDatabase(userDB).GetContainer(userTable);
            Microsoft.Azure.Cosmos.Container table = myClient.GetContainer(userDB, userTable);

            foreach (Disk currentDisk in disks)
                await table.CreateItemAsync<Disk>(currentDisk);
            */

            /*** Business *** /

             //// Read user choice from screen
             //string userDB = comboBox_BDsFromCloud.Text;
             //string userTable = comboBox_AllTablesFromCloud.Text;

            //string BusinessAsStr = richTextBox_DataToCloud.Text;
            //List<Business> business = Business.ConvertStringIntoListOfBusiness(BusinessAsStr);

            //MessageBox.Show("I have read " + business.Count + " objects");

            ////Microsoft.Azure.Cosmos.Container table = myClient.GetDatabase(userDB).GetContainer(userTable);
            //Microsoft.Azure.Cosmos.Container table = myClient.GetContainer(userDB, userTable);

            //foreach (Business currentBusines in business)
            //    await table.CreateItemAsync<Business>(currentBusines);


            */

        }

        private async Task performActivityInCloud(string selectedActivity, string userDB, string userTable, List<Student> students)
        {
            //Microsoft.Azure.Cosmos.Container table = myClient.GetDatabase(userDB).GetContainer(userTable);
            Microsoft.Azure.Cosmos.Container tableObj = myClient.GetContainer(userDB, userTable);

            bool isStudentExists;

            foreach (Student currentStudent in students)
            {
                try
                {
                    ItemResponse<Student> studentObj =
                        await tableObj.ReadItemAsync<Student>(currentStudent.id, new PartitionKey(currentStudent.id));

                    isStudentExists = true;
                }
                catch
                {
                    isStudentExists = false;
                }

                if (selectedActivity == "Insert" && !isStudentExists)
                    await tableObj.CreateItemAsync<Student>(currentStudent, new PartitionKey(currentStudent.id));

                else if (selectedActivity == "Replace" && isStudentExists)
                    await tableObj.ReplaceItemAsync<Student>(currentStudent, currentStudent.id, new PartitionKey(currentStudent.id));

                else if (selectedActivity == "Delete" && isStudentExists)
                    await tableObj.DeleteItemAsync<Student>(currentStudent.id, new PartitionKey(currentStudent.id));
            }
        }




        // Mtala 20 - with Teacher
        private async void btn_countAllObjects_Click(object sender, EventArgs e)
        {
            int countObjs = await countAllObjs();
            textBox_TotalNumOfObjects.Text = countObjs.ToString();
        }

        private async Task<int> countAllObjs()
        {
            int objCounter = 0;
            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container containerObj = myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                    objCounter++;
                            }
                        }
                    }
                }
            }
            return objCounter;
        }




        // Mtala 19 - with Teacher
        private async void button1_Click(object sender, EventArgs e)
        {
            string dbToCheck = textBox_DBName210125.Text;
            int numOfObj = await countObjForInputDB(dbToCheck);
            textBox_NumOfObjsInInputDB.Text = numOfObj.ToString();
        }

        private async Task<int> countObjForInputDB(string dbToCheck)
        {

            // Create DB if not exist
            DatabaseResponse dbResp = await myClient.CreateDatabaseIfNotExistsAsync(dbToCheck);

            int countObj = 0;

            Database dbObj = myClient.GetDatabase(dbToCheck);

            FeedIterator<ContainerProperties> tableIterator = 
                dbObj.GetContainerQueryIterator<ContainerProperties>();

            while (tableIterator.HasMoreResults)
            {
                foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                {
                    Microsoft.Azure.Cosmos.Container containerObj =
                        myClient.GetContainer(dbToCheck, currentTable.Id);

                    FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

                    while (studentIterator.HasMoreResults)
                    {
                        foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                            countObj++;
                    }
                }
            }
            return countObj;
        }




        // Mtala 18 - with Teacher
        private async void btn_CountObjInInputTable_Click(object sender, EventArgs e)
        {
            string userDB = textBox_DBName21012025.Text;
            string userTable = textBox_Table21012025.Text;

            int count = await countObjForInputTable(userDB, userTable);
            textBox_TableObjCounter.Text = count.ToString();
        }

        private async Task<int> countObjForInputTable(string userDB, string userTable)
        {

            // Create DB and table if not exists
            DatabaseResponse dbResp = await myClient.CreateDatabaseIfNotExistsAsync(userDB);

            if (dbResp.StatusCode == System.Net.HttpStatusCode.Created
                ||
                dbResp.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Database dbObj = dbResp.Database;

                ContainerResponse contResp = await dbObj.CreateContainerIfNotExistsAsync(userTable, "/id");
            }


            int objCounter = 0;

            Microsoft.Azure.Cosmos.Container containerObj =
                myClient.GetContainer(userDB, userTable);

            FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

            while (studentIterator.HasMoreResults)
            {
                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                    objCounter++;
            }

            return objCounter;
        }




        // Mtala 21 - alone
        private async void btn_GetResults21012025_Click(object sender, EventArgs e)
        {
            textBox_Results21012025.Text = await getTablesWithMaxObj();
        }

        private async Task<string> getTablesWithMaxObj()
        {
            string result = "";
            int maxObjInTable = 0;

            FeedIterator<DatabaseProperties> dbIterator =
               myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator =
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            int objCounter = 0;

                            Microsoft.Azure.Cosmos.Container containerObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                    objCounter++;
                            }

                            if (objCounter > maxObjInTable)
                            {
                                maxObjInTable = objCounter;
                                result = (currentDB.Id + "-" + currentTable.Id + " "); // Replace result with the new max
                            }
                            else if (objCounter == maxObjInTable)
                                result += (currentDB.Id + "-" + currentTable.Id + " "); // Append to result for ties
                        }
                    }
                }
            }
            return result;
        }




        // Mtala 22 - alone
        private async void btn_ForMatala22_Click(object sender, EventArgs e)
        {
            comboBox_ResultsForMatala22.DataSource = await getDBsNameLenEvenWithOddTables4Objs();
        }

        private async Task<List<string>> getDBsNameLenEvenWithOddTables4Objs()
        {
            List<string> results = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    // אם אורך שם מסד הנתונים הינו אי זוגי - המשך למסד הנתונים הבא
                    if (currentDB.Id.Length % 2 != 0) continue;

                    // if the code came here then we are starting a new DB investigation
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    int countTablesInDB = 0;
                    int countObjsInDB = 0;
                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            countTablesInDB++;

                            Microsoft.Azure.Cosmos.Container containerObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                    countObjsInDB++;
                            }
                        }
                    }
                    // אם כמות האובייקטים במסד הנתונים=4 וגם כמות הטבלאות במסד זוגי 
                    if (countObjsInDB == 4 && countTablesInDB % 2 != 0) results.Add("DB: " + currentDB.Id);
                }
            }
            if (results.Count == 0) results.Add("No DBs....");
            return results;
        }




        // Mtala 12 ב - - alone
        private async void btn_ForMatala12B_Click(object sender, EventArgs e)
        {
            string userNumAsStr = textBox_ForMatala12B.Text;
            comboBox_ForMatala12B.DataSource = await getTablesLengthMoreThanNum(userNumAsStr);
        }

        private async Task<List<string>> getTablesLengthMoreThanNum(string userNumAsStr)
        {
            int num = Convert.ToInt32(userNumAsStr);
            List<string> results = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);
                    bool skipDB = false;

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults && !skipDB)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            if (currentTable.Id.Length > num)
                            {
                                results.Add(currentDB.Id + "-" + currentTable.Id);
                                skipDB = false;
                                break;
                            }

                        }
                    }
                }
            }
            if (results.Count == 0) results.Add("No DBs with " + num + "Length Tables");
            return results;
        }




        // Mtala 12 סעיף א - ג - - alone
        private async void btn_ForMatala12CA_Click(object sender, EventArgs e)
        {
            string userNumAsStr = textBox_ForMatala12CA.Text;
            textBox_ResultsForMatala12CA.Text = await getDBsLengthTablesMoreThanNum(userNumAsStr);
        }

        private async Task<string> getDBsLengthTablesMoreThanNum(string userNumAsStr)
        {
            int num = Convert.ToInt32(userNumAsStr);
            string results = "";

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);
                    bool skipDB = false;

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults && !skipDB)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            if (currentTable.Id.Length > num)
                            {
                                results += (currentDB.Id + ", ");
                                skipDB = false;
                                break;
                            }
                        }
                    }
                }
            }
            if (results.Length == 0) results = ("No DBs with " + num + "Length Tables");
            return results;
        }




        // Mtala 12 סעיף ב - ג - - alone
        private async void button_ForMatala12CB_Click(object sender, EventArgs e)
        {
            string userNumAsStr = textBox_ForMatala12CB.Text;
            textBox_ResultsForMatala12CB.Text = await getMaxDBsLengthTablesMoreThanNum(userNumAsStr);
        }

        private async Task<string> getMaxDBsLengthTablesMoreThanNum(string userNumAsStr)
        {
            int num = Convert.ToInt32(userNumAsStr);
            int maxTablesInDB = 0;
            string results = "";

            FeedIterator<DatabaseProperties> dbIterator = myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);
                    int countTablesInDB = 0;

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            if (currentTable.Id.Length > num)
                                countTablesInDB++;
                        }
                    }

                    if (countTablesInDB > maxTablesInDB)
                    {
                        maxTablesInDB = countTablesInDB;
                        results = "DB:" + currentDB.Id + ", "; // Replace result with the new max
                    }

                    else if (countTablesInDB == maxTablesInDB)
                        results += "DB:" + currentDB.Id + ", "; // Append to result for ties         


                    // אם המוחזר הוא COMBOBOX
                    //// Handle updating maxTablesInDB and results without using Clear
                    //if (countTablesInDB > maxTablesInDB)
                    //{
                    //    maxTablesInDB = countTablesInDB;
                    //    results = new List<string> { "DB: " + currentDB.Id }; // Create a new list for new max
                    //}
                    //else if (countTablesInDB == maxTablesInDB)
                    //{
                    //    results.Add("DB: " + currentDB.Id); // Append to the list for ties
                    //}
                }
            }

            if (results.Length == 0) results = "No DBs with " + num + "Length Tables";
            return results;
        }




        // Not Matala - with Teacher
        private async void btn_GetStudentsEx1_Click(object sender, EventArgs e)
        {
            string sFirstName = textBox_StudentFirstName.Text;
            string courseName = textBox_CourseName.Text;
            comboBox_StudentsEx1.DataSource = await getStudentsByNameAndCourse(sFirstName, courseName);
        }

        private async Task<List<string>> getStudentsByNameAndCourse(string sFirstName, string courseName)
        {
            List<string> results = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator = 
                myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = 
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container containerObj = 
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                {
                                    if (currentStudent.FirstName == null
                                        ||
                                        !currentStudent.FirstName.Equals(sFirstName))
                                        continue;

                                    Course[] studentCourses = currentStudent.Courses;

                                    if (studentCourses == null) continue;

                                    foreach (Course course in studentCourses)
                                    {
                                        if (course == null
                                            ||
                                            course.CourseName == null
                                            ||
                                            !course.CourseName.Equals(courseName))
                                            continue;

                                        results.Add("Student ID: " + currentStudent.id + 
                                                    " - Table: " + currentTable.Id +" - DB: " + currentDB.Id);
                                        break; // מספיק לפחות אחד בטבלה
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (results.Count == 0) results.Add("No Students");
            return results;
        }




        // Not Matala - alone
        private async void btn_StudentsEx2_Click(object sender, EventArgs e)
        {
            comboBox_StudentsEx2.DataSource = await getStudentsWith2AddrAndAtLeast3Courses();
        }

        private async Task<List<string>> getStudentsWith2AddrAndAtLeast3Courses()
        {
            List<string> results = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    // if the code came here then we are starting a new DB investigation
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container containerObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                {
                                    int countAdd = 0;
                                    int countCourse = 0;
                                    Course[] studentCourses = currentStudent.Courses;
                                    Address[] studentAddresses = currentStudent.Addresses;

                                    if (studentCourses == null || studentAddresses == null)
                                        continue;

                                    foreach (Course course in studentCourses)
                                    {
                                        if (course != null)
                                            countCourse++;

                                        if (countCourse == 3) break;
                                    }
                                    if (countCourse < 3)
                                        continue;

                                    foreach (Address address in studentAddresses)
                                    {
                                        if (address != null)
                                            countAdd++;
                                    }
                                    if (countAdd == 2)
                                        results.Add("Student ID: " + currentStudent.id + " - Table: " + currentTable.Id + " - DB: " + currentDB.Id);
                                }
                            }
                        }
                    }
                }
            }
            if (results.Count == 0) results.Add("No Students");
            return results;
        }



        /////////////////////////////////////
        // Not Matala - alone - Canot Solve it
        private async void btn_NumOfMovies_Click(object sender, EventArgs e)
        {
            string movieName = textBox_MovieName.Text;
            int result = await getNumOfMoviesOfAllActors(movieName);
            textBox_NumOfMovies.Text = result.ToString();
        }

        private async Task<int> getNumOfMoviesOfAllActors(string movieName)
        {
            int sum = 0;
            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    // if the code came here then we are starting a new DB investigation
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container containerObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Movie> movieIterator = containerObj.GetItemQueryIterator<Movie>();

                            while (movieIterator.HasMoreResults)
                            {
                                foreach (Movie currentMovie in await movieIterator.ReadNextAsync())
                                {
                                    if (currentMovie == null
                                        ||
                                        currentMovie.Name == null
                                        ||
                                        !currentMovie.Name.Equals(movieName))
                                        continue;

                                    Actor[] movieActors = currentMovie.Actors;
                                    foreach (Actor actor in movieActors) ;

                                }
                            }
                        }
                    }
                }
            }
            return sum;
        }
        ///////////////////////////////////




        // Not Matala - alone
        private async void btn_GetAvgAndCount_Click(object sender, EventArgs e)
        {
            string teacher = textBox_Teacher040225.Text;
            string course = textBox_Course040225.Text;

            textBox_NumOfStudentsAndAvg.Text = await countStudentAndCalcAvg(teacher, course);
        }

        private async Task<string> countStudentAndCalcAvg(string teacher, string course)
        {
            int countStudents = 0;
            int gradesSum = 0;

            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    // if the code came here then we are starting a new DB investigation
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container containerObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                {

                                    Course[] studentCourses = currentStudent.Courses;

                                    if (studentCourses == null) continue;

                                    foreach (Course currentCourse in studentCourses)
                                    {
                                        if (currentCourse == null
                                            ||
                                            currentCourse.CourseName == null
                                            ||
                                            !currentCourse.CourseName.Equals(course)
                                            ||
                                            currentCourse.Teacher == null
                                            ||
                                            !currentCourse.Teacher.Equals(teacher))
                                            continue;

                                        gradesSum += currentCourse.Grade;
                                        countStudents++;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return course + " was taught by " + teacher + " for " + countStudents +
                   " students and the average grade was " + (countStudents > 0 ? ((double)gradesSum / countStudents) : 0);
        }




        // Not Matala - with Teacher
        private async void btn_GetFirstName040225_Click(object sender, EventArgs e)
        {
            string db = textBox_DBnameFor040225.Text;
            string table = textBox_TableNameFor040225.Text;
            string sId = textBox_StudentId040225.Text;

            textBox_StudentFirstName040225.Text = await getFirstNameForInputInId(db, table, sId);
        }

        private async Task<string> getFirstNameForInputInId(string db, string table, string sId)
        {
            try
            {
                Microsoft.Azure.Cosmos.Container tableObj = myClient.GetContainer(db, table);

                // for this we make try and catch cause if not program broke
                ItemResponse<Student> studentObj = await tableObj.ReadItemAsync<Student>(sId, new PartitionKey(sId)); 

                Student student = studentObj.Resource;
                return (string.IsNullOrEmpty(student.FirstName) ?
                        "The student exists, but first name is not documented" : student.FirstName);
            }
            catch
            {
                return "This student doesn't exists";
            }
        }




        // Matala 27 - with Teacher 
        private async void btn_getStudentRecordCRUD2_Click(object sender, EventArgs e)
        {
            string db = textBox_DBcrud2.Text;
            string table = textBox_TableCrud2.Text;
            string sId = textBox_sIDcrud2.Text;

            richTextBox_DataForCRUD2.Text = await getStudent(db, table, sId);
        }

        private async Task<string> getStudent(string db, string table, string sId)
        {
            try
            {
                Microsoft.Azure.Cosmos.Container tableObj = myClient.GetContainer(db, table);

                ItemResponse<Student> studentObj = await tableObj.ReadItemAsync<Student>(sId, new PartitionKey(sId));

                Student student = studentObj.Resource;
                return student.ToString();
            }

            catch
            {
                return "This student doesn't exists";
            }
        }




        // Matala 23 - alone
        private async void btn_GetResultForMatla23_Click(object sender, EventArgs e)
        {
            string db = textBox_DBNameForMatala23.Text;
            string table = textBox_TableNameForMatala23.Text;

            textBox_ResultForMatala23.Text = await getStudentIdWithDemands(db, table);
        }

        private async Task<string> getStudentIdWithDemands(string db, string table)
        {
            string result = "";

            Microsoft.Azure.Cosmos.Container tableObj = myClient.GetContainer(db, table);

            FeedIterator<Student> studentIterator = tableObj.GetItemQueryIterator<Student>();

            while (studentIterator.HasMoreResults)
            {
                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                {
                    if (currentStudent.FirstName == null
                        ||
                        !currentStudent.FirstName.Contains('L'))
                        continue;


                    Address[] studentAddresses = currentStudent.Addresses;
                    Course[] studentCourses = currentStudent.Courses;

                    if (studentAddresses == null
                        ||
                        studentCourses == null)
                        continue;

                    bool isCityFound = false;
                    foreach (Address address in studentAddresses)
                    {
                        if (address != null && address.City != null && address.City.Equals("Haifa"))
                        {
                            isCityFound = true;
                            break;
                        }
                    }
                    if (!isCityFound) continue;


                    int countCourse = 0;
                    foreach (Course course in studentCourses)
                    {
                        if (course != null)
                            countCourse++;
                    }

                    if (countCourse == 2)
                        result += currentStudent.id + ", ";
                }
            }
            if (result.Length == 0) result = "This student doesn't exists";
            return result;
        }




        // Matala 24 - alone
        private async void btn_GetResultsForMatal24_Click(object sender, EventArgs e)
        {
            string db = textBox_DBNameForMatal24.Text;
            string table = textBox_TableNameForMatal24.Text;
            string sId = textBox__sIdForMatal24.Text;
            string sLastName = textBox_sLastNameForMatal24.Text;

            Boolean result = await isStudentExists(db, table, sId, sLastName);
            textBox_ResultForMatla24.Text = Convert.ToString(result);
        }

        private async Task<bool> isStudentExists(string db, string table, string sId, string sLastName)
        {
            try
            {
                Microsoft.Azure.Cosmos.Container tableObj = myClient.GetContainer(db, table);

                ItemResponse<Student> studentObj = await tableObj.ReadItemAsync<Student>(sId, new PartitionKey(sId));

                Student student = studentObj.Resource;
                return (!string.IsNullOrEmpty(student.LastName)
                        &&
                        student.LastName.Equals(sLastName));
            }

            catch
            {
                return false;
            }
        }




        // Matala 25 - alone
        private async void btn_GetResultsForMatla25_Click(object sender, EventArgs e)
        {
            string db = textBox_DBNameForMatla25.Text;
            string table = textBox_TableNameForMatla25.Text;
            string sId = textBox_sIdForMatla25.Text;

            textBox_ResultsForMatla25.Text = await GetCoursesAmount(db, table, sId);
        }

        private async Task<string> GetCoursesAmount(string db, string table, string sId)
        {
            try
            {
                Microsoft.Azure.Cosmos.Container tableObj = myClient.GetContainer(db, table);

                ItemResponse<Student> studentObj = await tableObj.ReadItemAsync<Student>(sId, new PartitionKey(sId));

                Student student = studentObj.Resource;

                return student.Courses == null ?
                    "The student exists, but Courses is not documented" :
                    Convert.ToString(student.Courses.Length);
            }

            catch
            {
                return "Student with id " + sId + " not exists";
            }
        }




        // Matala 28 - alone
        private async void btn_GetFillterForMatala28_Click(object sender, EventArgs e)
        {
            string db = textBox_DBNameForMatala28.Text;
            string table = textBox_TableNameForMatala28.Text;
            string firstName = textBox_FirstNameForMatala28.Text;
            string city = textBox_CityForMatala28.Text;
            string CourseName = textBox_CourseNameForMatala28.Text;

            richTextBox_FillteredResultForMatala28.Text = await getFillterdStudentsInfo(db, table, firstName,
                                                                                        city, CourseName);
        }

        private async Task<string> getFillterdStudentsInfo(string db, string table, string firstName,
                                                           string city, string courseName)
        {
            string result = "";

            Microsoft.Azure.Cosmos.Container tableObj = myClient.GetContainer(db, table);

            FeedIterator<Student> studentIterator = tableObj.GetItemQueryIterator<Student>();

            while (studentIterator.HasMoreResults)
            {
                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                {
                    if (currentStudent.FirstName == null
                        ||
                        !currentStudent.FirstName.Equals(firstName))
                        continue;


                    Address[] studentAddresses = currentStudent.Addresses;
                    Course[] studentCourses = currentStudent.Courses;

                    if (studentAddresses == null
                        ||
                        studentCourses == null)
                        continue;

                    bool isAddressExist = false;
                    foreach (Address address in studentAddresses)
                        if (address != null && address.City != null && address.City.Equals(city))
                        {
                            isAddressExist = true;
                            break;
                        }
                    if (!isAddressExist) continue;

                    foreach (Course course in studentCourses)
                        if (course != null && course.CourseName != null && course.CourseName.Equals(courseName))
                        {
                            result += "\n***************************************************************\n" +
                                        currentStudent.ToString();
                            break;
                        }                       
                }
            }
            if (result.Length == 0) result = "This student doesn't exists";

            return result;

        }




        // Matala 26 - alone
        private async void btn_ForMatala26_Click(object sender, EventArgs e)
        {
            textBox_ForMatala26.Text = await getAvgStudentWithMaxCourses();
        }

        private async Task<string> getAvgStudentWithMaxCourses()
        {
            string results = "";
            int maxCourses = 0;

            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {
                    // if the code came here then we are starting a new DB investigation
                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator = dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container containerObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = containerObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                {
                                    Course[] studentCourses = currentStudent.Courses;

                                    if (studentCourses == null || studentCourses.Length == 0) continue;

                                    int countCourses = 0;
                                    int sumGrades = 0;
                                    foreach (Course course in studentCourses)
                                    {
                                        if (course == null || course.Grade == 0)
                                            continue;

                                        sumGrades += course.Grade;
                                        countCourses++;
                                    }

                                    if (countCourses == 0) continue;

                                    string sName = string.IsNullOrEmpty(currentStudent.FirstName) ? "No Name" : currentStudent.FirstName;

                                    if (countCourses > maxCourses)
                                    {
                                        maxCourses = countCourses;
                                        results = "[Student Name: " + sName +
                                                  " Courses Average: " + (double)sumGrades / countCourses + "]"; // Replace result with the new max
                                    }
                                    else if (countCourses == maxCourses)
                                        results += "[Student Name: " + sName +
                                                 " Courses Average: " + (double)sumGrades / countCourses + "]";// Append to result for ties  
                                }
                            }
                        }
                    }
                }
            }
            if (results.Length == 0) results = "All Students dont have Courses";
            return results;
        }




        // Not Matala - with Teacher + Mtala 29
        private async void btn_GetResults110225_Click(object sender, EventArgs e)
        {
            string firstNameForFilter = textBox_FirstName110225.Text;
            string courseNameForFilter = textBox_Course110225.Text;
            string teacherNameForFilter = textBox_Teacher110225.Text;
            int minGradeForFilter = Convert.ToInt32(textBox_MinGrader110225.Text);

            richTextBox_Results110225.Text = await getStudentsByFilter(firstNameForFilter,
                                                                       courseNameForFilter,
                                                                       teacherNameForFilter,
                                                                       minGradeForFilter);

        }

        private async Task<string> getStudentsByFilter(string firstNameForFilter, string courseNameForFilter,
                                                       string teacherNameForFilter, int minGradeForFilter)
        {
            string result = string.Empty; // string result = "";

            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {

                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator =
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container tableObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = tableObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                {
                                    if (string.IsNullOrEmpty(currentStudent.FirstName)
                                        ||
                                        !currentStudent.FirstName.Equals(firstNameForFilter))
                                        continue;

                                    Course[] coursesOfCurrentStudent = currentStudent.Courses;

                                    if (coursesOfCurrentStudent == null || coursesOfCurrentStudent.Length == 0) continue;

                                    foreach (Course currentCourse in coursesOfCurrentStudent)
                                    {
                                        if (currentCourse == null
                                           ||
                                           currentCourse.CourseName == null
                                           ||
                                           !currentCourse.CourseName.Equals(courseNameForFilter)
                                           ||
                                           currentCourse.Teacher == null
                                           ||
                                           !currentCourse.Teacher.Equals(teacherNameForFilter)
                                           ||
                                           currentCourse.Grade < minGradeForFilter)
                                            continue;

                                        result += currentDB.Id + " - " + currentTable.Id + " - " +
                                                  currentStudent.LastName + " - " + currentCourse.Grade + "\n";

                                        break; // להדפיס אותו פעם אחת בלבד
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (result.Length == 0) result = "No such student!";
            return result;
        }




        // Not Matala - with Teacher - delete + + Mtala 29
        private async void btn_DeleteStudentsFromEx1_Click(object sender, EventArgs e)
        {
            string firstNameForFilter = textBox_FirstName110225.Text;
            string courseNameForFilter = textBox_Course110225.Text;
            string teacherNameForFilter = textBox_Teacher110225.Text;
            int minGradeForFilter = Convert.ToInt32(textBox_MinGrader110225.Text);

            await performDeleteInCloud(firstNameForFilter, courseNameForFilter,
                                       teacherNameForFilter, minGradeForFilter);

        }

        private async Task performDeleteInCloud(string firstNameForFilter, string courseNameForFilter,
                                                string teacherNameForFilter, int minGradeForFilter)
        {

            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {

                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator =
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container tableObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = tableObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                {
                                    if (string.IsNullOrEmpty(currentStudent.FirstName)
                                        ||
                                        !currentStudent.FirstName.Equals(firstNameForFilter))
                                        continue;

                                    Course[] coursesOfCurrentStudent = currentStudent.Courses;

                                    if (coursesOfCurrentStudent == null || coursesOfCurrentStudent.Length == 0) continue;

                                    foreach (Course currentCourse in coursesOfCurrentStudent)
                                    {
                                        if (currentCourse == null
                                           ||
                                           currentCourse.CourseName == null
                                           ||
                                           !currentCourse.CourseName.Equals(courseNameForFilter)
                                           ||
                                           currentCourse.Teacher == null
                                           ||
                                           !currentCourse.Teacher.Equals(teacherNameForFilter)
                                           ||
                                           currentCourse.Grade < minGradeForFilter)
                                            continue;

                                        await tableObj.DeleteItemAsync<Student>(currentStudent.id,
                                                                                new PartitionKey(currentStudent.id));

                                        break; // to delete it one time and break cause if not break delete somthing not exist 
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }




        // Not Matala - Alone - Add 5 Points + + Mtala 29
        private async void btn_Bonus5Points_Click(object sender, EventArgs e)
        {
            string firstNameForFilter = textBox_FirstName110225.Text;
            string courseNameForFilter = textBox_Course110225.Text;
            string teacherNameForFilter = textBox_Teacher110225.Text;
            int minGradeForFilter = Convert.ToInt32(textBox_MinGrader110225.Text);

            await updateBounosInCloud(firstNameForFilter, courseNameForFilter,
                                       teacherNameForFilter, minGradeForFilter);
        }

        private async Task updateBounosInCloud(string firstNameForFilter, string courseNameForFilter,
                                         string teacherNameForFilter, int minGradeForFilter)
        {

            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {

                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator =
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container tableObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Student> studentIterator = tableObj.GetItemQueryIterator<Student>();

                            while (studentIterator.HasMoreResults)
                            {
                                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                                {
                                    if (string.IsNullOrEmpty(currentStudent.FirstName)
                                        ||
                                        !currentStudent.FirstName.Equals(firstNameForFilter))
                                        continue;

                                    Course[] coursesOfCurrentStudent = currentStudent.Courses;

                                    if (coursesOfCurrentStudent == null || coursesOfCurrentStudent.Length == 0) continue;

                                    foreach (Course currentCourse in coursesOfCurrentStudent)
                                    {
                                        if (currentCourse == null
                                           ||
                                           currentCourse.CourseName == null
                                           ||
                                           !currentCourse.CourseName.Equals(courseNameForFilter)
                                           ||
                                           currentCourse.Teacher == null
                                           ||
                                           !currentCourse.Teacher.Equals(teacherNameForFilter)
                                           ||
                                           currentCourse.Grade < minGradeForFilter)
                                            continue;

                                        currentCourse.Grade = Math.Min(100, currentCourse.Grade + 5);

                                        await tableObj.ReplaceItemAsync<Student>(currentStudent, // Contain the modified grade!
                                                                                 currentStudent.id,
                                                                                 new PartitionKey(currentStudent.id));
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }




        // Not Matala - Alone - Item Iterator Ex3
        private async void btn_GetMovies110225_Click(object sender, EventArgs e)
        {
            int movieLen = Convert.ToInt32(textBox_MovieLen110225.Text);
            int numofActors = Convert.ToInt32(textBox_MaxNumOfActors110225.Text);
            int maxSumOfSalaries = Convert.ToInt32(textBox_MaxSumOfSalaries110225.Text);

            comboBox_Movies110225.DataSource = await getMovies(movieLen, numofActors, maxSumOfSalaries);
        }

        private async Task<List<string>> getMovies(int movieLen, int numofActors, int maxSumOfSalaries)
        {
            List<string> result = new List<string>();

            FeedIterator<DatabaseProperties> dbIterator =
                 myClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDB in await dbIterator.ReadNextAsync())
                {

                    Database dbObj = myClient.GetDatabase(currentDB.Id);

                    FeedIterator<ContainerProperties> tableIterator =
                        dbObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTable in await tableIterator.ReadNextAsync())
                        {
                            Microsoft.Azure.Cosmos.Container tableObj =
                                myClient.GetContainer(currentDB.Id, currentTable.Id);

                            FeedIterator<Movie> movieIterator = tableObj.GetItemQueryIterator<Movie>();

                            while (movieIterator.HasMoreResults)
                            {
                                foreach (Movie currentMovie in await movieIterator.ReadNextAsync())
                                {
                                    if (currentMovie.Len != movieLen) continue;

                                    Actor[] actorsInCurrentMovie = currentMovie.Actors;

                                    if (actorsInCurrentMovie == null || actorsInCurrentMovie.Length != numofActors) continue;

                                    double maxSum = 0;
                                    foreach (Actor currentActor in actorsInCurrentMovie)
                                    {
                                        if (currentActor == null) continue;

                                        maxSum += currentActor.Salary;
                                    }

                                    if (maxSum > maxSumOfSalaries) continue;

                                    result.Add(currentDB.Id + " - " + currentTable.Id + " - " + currentMovie.id);
                                }
                            }
                        }
                    }
                }
            }
            if (result.Count == 0) result.Add("No such movies!");
            return result;
        }




        // Not Matala - With Teacher Item Iterator Ex5
        private async void button_InsertObjects_Click(object sender, EventArgs e)
        {
            string db = textBox_DB180225.Text;
            string table = textBox_Table180225.Text;
            string sFirstName = textBox_FirstName180225.Text;
            string courseName = textBox_Course180225.Text;
            string teacher = textBox_Teacher180225.Text;

            await insertObjects(db, table, sFirstName, courseName, teacher);
        }

        private async Task insertObjects(string db, string table, string sFirstName, string courseName, string teacher)
        {
            Microsoft.Azure.Cosmos.Container tableObj = myClient.GetContainer(db, table);

            FeedIterator<Student> studentIterator = tableObj.GetItemQueryIterator<Student>();

            while (studentIterator.HasMoreResults)
            {
                foreach (Student currentStudent in await studentIterator.ReadNextAsync())
                {
                    if (currentStudent.FirstName == null
                        ||
                        !currentStudent.FirstName.Equals(sFirstName))
                        continue;

                    Course[] courses = currentStudent.Courses;

                    if (courses == null || courses.Length == 0) continue;

                    foreach (Course currentCourse in courses)
                    {
                        if (currentCourse == null
                           ||
                           currentCourse.CourseName == null
                           ||
                           !currentCourse.CourseName.Equals(courseName)
                           ||
                           currentCourse.Teacher == null
                           ||
                           !currentCourse.Teacher.Equals(teacher))
                            continue;

                        // About to insert a new student object where:
                        // 1. he/she will have my name
                        // 2. he/she will be registered to the above course (and we will set it as mandatory)
                        Student lior = new Student();
                        lior.id = Guid.NewGuid().ToString();
                        lior.FirstName = "Lior";
                        lior.Courses = new Course[1];

                        Course requestedCourse = new Course();
                        requestedCourse.CourseName = currentCourse.CourseName;
                        requestedCourse.Teacher = currentCourse.Teacher;
                        requestedCourse.Mandatory = true;

                        lior.Courses[0] = requestedCourse;

                        await tableObj.CreateItemAsync<Student>(lior);
                    }
                }
            }
        }
    }
}
