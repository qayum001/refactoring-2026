using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _2DPixelShooterGame.GameScripts;
using System.Data.SQLite;
namespace _2DPixelShooterGame.DatabaseScripts
{
    public class DatabaseController
    {
        private DatabaseController() { }
        private static DatabaseController instance;
        private static readonly object _lock = new object();
        private SQLiteConnection sqlConnection;
        private SQLiteDataAdapter sqlDataAdapter;
        public DataSet DataSet;
        public static DatabaseController Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new DatabaseController();
                            instance.DataSet = new DataSet();

                        }
                    }
                }
                return instance;
            }
            private set { instance = value; }
        }

        public bool HasConnection()
        {
            return Instance.sqlConnection == null;
        }
        
        public void GetAllTablesData()
        {
            sqlDataAdapter = new SQLiteDataAdapter();
            string cmd = "SELECT * FROM PLAYERS;" +
                "SELECT * FROM MAPS;" +
                "SELECT * FROM WEAPONS;" +
                "SELECT * FROM ITEMS;" +
                "SELECT PLAYER_NAME,CREATED_AT,PLAY.* FROM PLAY,PLAYERS WHERE PLAY.PLAYER_ID = PLAYERS.PLAYER_ID;" +
                "SELECT * FROM OWN;" +
                "SELECT * FROM INVENTORY;";
            sqlDataAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            try
            {
                sqlDataAdapter.SelectCommand = new SQLiteCommand(cmd, sqlConnection);
                sqlDataAdapter.TableMappings.Add("Table", "PLAYERS");
                sqlDataAdapter.TableMappings.Add("Table1", "MAPS");
                sqlDataAdapter.TableMappings.Add("Table2", "WEAPONS");
                sqlDataAdapter.TableMappings.Add("Table3", "ITEMS");
                sqlDataAdapter.TableMappings.Add("Table4", "PLAY");
                sqlDataAdapter.TableMappings.Add("Table5", "OWN");
                sqlDataAdapter.TableMappings.Add("Table6", "INVENTORY");
                // SQLite reports no key columns for the PLAY join, so refilling would duplicate rows instead of merging them.
                this.DataSet.Clear();
                sqlDataAdapter.Fill(this.DataSet);
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }
        public void DoConnect(string Server, string Database, string Trusted, string UID, string PWD)
        {
            // SQLite: the database is a local file named after the "Database" field (e.g. GAME.db).
            // Server, Trusted, UID and PWD are SQL Server settings and are not used by SQLite.
            var dbFile = Path.Combine(AppContext.BaseDirectory, Database + ".db");
            var isNewDatabase = !File.Exists(dbFile);
            var strbuilder = new SQLiteConnectionStringBuilder();
            strbuilder.DataSource = dbFile;
            strbuilder.ForeignKeys = true;
            this.sqlConnection = new SQLiteConnection(strbuilder.ToString());
            if (this.sqlConnection.State != ConnectionState.Open)
            {
                DoOpenConnection();
                if (isNewDatabase)
                    CreateDatabase();
                GetAllTablesData();
            }
        }
        private void CreateDatabase()
        {
            var script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "SQL File", "GameDatabase.sqlite.sql"));
            new SQLiteCommand(script, sqlConnection).ExecuteNonQuery();
        }
        //Players
        public string InsertPlayerData(string Pname)
        {
            string sqlStr = @"INSERT INTO PLAYERS (PLAYER_ID,PLAYER_NAME,HP,AMMO,GOLD,CREATED_AT)
                            SELECT @PID,@PNAME,@HP,@AMMO,@GOLD,@CREATED_AT
                            WHERE NOT EXISTS (
                                SELECT * FROM PLAYERS
                                WHERE PLAYER_ID = @PID
                            )";
            var stt = DataSet.Tables["PLAYERS"].Rows.Count;
            var stt_str = stt < 9 ? ("P0" + (stt + 1).ToString()) : ("P" + (stt + 1).ToString());
            SQLiteCommand sqlCommand = new SQLiteCommand(sqlStr, sqlConnection);
            sqlCommand.Parameters.Add("@PID", DbType.String).Value = stt_str;
            sqlCommand.Parameters.Add("@PNAME", DbType.String).Value = Pname;
            sqlCommand.Parameters.Add("@HP", DbType.Int32).Value = 100;
            sqlCommand.Parameters.Add("@AMMO", DbType.Int32).Value = 0;
            sqlCommand.Parameters.Add("@GOLD", DbType.Int32).Value = 0;
            sqlCommand.Parameters.Add("@CREATED_AT", DbType.DateTime).Value = DateTime.Now;
            sqlCommand.ExecuteNonQuery();
            GetAllTablesData();
            return stt_str;
        }
        public List<string> GetPlayerData(string PID)
        {
            var store = new List<string>();
            var tb = this.DataSet.Tables["PLAYERS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["PLAYER_ID"] };
            DataRow row = tb.Rows.Find(PID);
            if (row != null)
            {
                foreach (var value in row.ItemArray)
                {
                    store.Add(value.ToString());
                }
                return store;
            }
            return null;
        }
        public string GetPlayerName(string PID)
        {
            var store = new List<string>();
            var tb = this.DataSet.Tables["PLAYERS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["PLAYER_ID"] };
            DataRow row = tb.Rows.Find(PID);
            if (row != null)
            {
                return row["PLAYER_NAME"].ToString();
            }
            return "";
        }
        public string GetPlayerCreateTime(string PID)
        {
            var store = new List<string>();
            var tb = this.DataSet.Tables["PLAYERS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["PLAYER_ID"] };
            DataRow row = tb.Rows.Find(PID);
            if (row != null)
            {
                return row["CREATED_AT"].ToString();
            }
            return "";
        }
        public void UpdatePlayerHP(string PID, int HP)
        {
            string cmd = "UPDATE PLAYERS SET HP = HP + @HP WHERE PLAYER_ID = @PID";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@HP", DbType.Int32).Value = HP;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }
        public void UpdatePlayerAmmo(string PID, int Ammo)
        {
            string cmd = "UPDATE PLAYERS SET AMMO = AMMO + @AMMO WHERE PLAYER_ID = @PID";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@AMMO", DbType.Int32).Value = Ammo;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }
        public void UpdatePlayerGold(string PID, int Gold)
        {
            string cmd = "UPDATE PLAYERS SET GOLD = GOLD + @GOLD WHERE PLAYER_ID = @PID";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@GOLD", DbType.Int32).Value = Gold;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }
        //Maps
        public string GetMapName(string Map_ID)
        {
            var tb = this.DataSet.Tables["MAPS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["MAP_ID"] };
            DataRow row = tb.Rows.Find(Map_ID);
            if (row != null)
            {
                return row[1].ToString();
            }
            return "";
        }
        //Weapons
        public string GetCurrentWeaponID(string Player_ID)
        {
            var tb = this.DataSet.Tables["OWN"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["PLAYER_ID"] };
            DataRow row = tb.Rows.Find(Player_ID);
            if (row != null)
            {
                return row[1].ToString();
            }
            return "";
        }
        public string GetNextWeaponID(string CurrentWeapon_ID)
        {
            var tb = this.DataSet.Tables["WEAPONS"];
            var letters = new string(CurrentWeapon_ID.Where(char.IsLetter).ToArray());
            var numbers = new string(CurrentWeapon_ID.Where(char.IsDigit).ToArray());
            if (int.TryParse(numbers, out int number))
            {
                number++;
                return letters + number.ToString("D2");
            }
            return "";
        }
        public string GetWeaponName(string WID)
        {
            var tb = this.DataSet.Tables["WEAPONS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["WEAPON_ID"] };
            var row = tb.Rows.Find(WID);
            if (row != null)
                return row["WEAPON_NAME"].ToString(); ;
            return "-";
        }
        public string GetWeaponPrice(string WID)
        {
            var tb = this.DataSet.Tables["WEAPONS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["WEAPON_ID"] };
            var row = tb.Rows.Find(GetNextWeaponID(WID));
            if (row != null)
                return row["Price"].ToString();
            return "";
        }
        public int GetWeaponDamage(string WID)
        {
            var tb = this.DataSet.Tables["WEAPONS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["WEAPON_ID"] };
            var row = tb.Rows.Find(WID);
            if (row != null)
                return int.Parse(row["Damage"].ToString());
            return 0;
        }
        //Items
        public string GetItemName(string IID)
        {
            var tb = this.DataSet.Tables["ITEMS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["ITEM_ID"] };
            var row = tb.Rows.Find(IID);
            if (row != null)
                return row["Item_Name"].ToString();
            return "";
        }
        public string GetItemInfo(string IID)
        {
            var tb = this.DataSet.Tables["ITEMS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["ITEM_ID"] };
            var row = tb.Rows.Find(IID);
            if (row != null)
                return row["Item_Info"].ToString();
            return "";
        }
        //Play
        public void UpdatePlayData(string PID, string MID, int STAGE, GameDifficulty DIFFICULTY, char ISVICTORY, int ATTEMPT)
        {
            string cmd = "UPDATE PLAY SET STAGE=@STAGE, DIFFICULTY=@DIFF, ISVICTORY=@RES, ATTEMPT =@ATTEMPT WHERE PLAYER_ID = @PID;\n" +
                "INSERT INTO PLAY SELECT @PID,@MID,@STAGE,@DIFF,@RES,@ATTEMPT WHERE changes() = 0;";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@MID", DbType.String).Value = MID;
            sqlCMD.Parameters.Add("@STAGE", DbType.Int32).Value = STAGE;
            sqlCMD.Parameters.Add("@DIFF", DbType.Int32).Value = (int)DIFFICULTY;
            sqlCMD.Parameters.Add("@RES", DbType.String).Value = ISVICTORY;
            sqlCMD.Parameters.Add("@ATTEMPT", DbType.Int32).Value = ATTEMPT;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }
        public void UpdatePlayStage(string PID, string MID, int STAGE)
        {
            string cmd = "UPDATE PLAY SET STAGE= @STAGE WHERE PLAYER_ID = @PID AND MAP_ID = @MID";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@MID", DbType.String).Value = MID;
            sqlCMD.Parameters.Add("@STAGE", DbType.Int32).Value = STAGE;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }
        public void UpdatePlayAttempt(string PID,string MID,int ATTEMPT)
        {
            string cmd = "UPDATE PLAY SET ATTEMPT= @ATTEMPT WHERE PLAYER_ID = @PID AND MAP_ID = @MID";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@MID", DbType.String).Value = MID;
            sqlCMD.Parameters.Add("@ATTEMPT", DbType.Int32).Value = ATTEMPT;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }

        public void UpdatePlayIsVictory(string PID, string MID, char isvictory)
        {
            string cmd = "UPDATE PLAY SET ISVICTORY= @VICTORY WHERE PLAYER_ID = @PID AND MAP_ID = @MID";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@MID", DbType.String).Value = MID;
            sqlCMD.Parameters.Add("@VICTORY", DbType.String).Value = isvictory;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }
        //Own
        public void UpdateOwnData(string PID, string WID)
        {
            string cmd = "UPDATE OWN SET WEAPON_ID = @WID WHERE PLAYER_ID = @PID;\n" +
                "INSERT INTO OWn SELECT @PID,@WID WHERE changes() = 0;";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@WID", DbType.String).Value = WID;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }
        //Inventory
        public void UpdateInventory(string PID, string IID, int Quantity)
        {
            string cmd = "UPDATE INVENTORY SET QUANTITY = QUANTITY + @Q WHERE PLAYER_ID = @PID AND ITEM_ID = @IID;\n" +
               "INSERT INTO INVENTORY SELECT @PID,@IID,@Q WHERE changes() = 0;";
            var sqlCMD = new SQLiteCommand(cmd, sqlConnection);
            sqlCMD.Parameters.Add("@PID", DbType.String).Value = PID;
            sqlCMD.Parameters.Add("@IID", DbType.String).Value = IID;
            sqlCMD.Parameters.Add("@Q", DbType.Int32).Value = Quantity;
            sqlCMD.ExecuteNonQuery();
            GetAllTablesData();
        }
        public void DoOpenConnection()
        {
            this.sqlConnection.Open();
        }
        public void DoCloseConnection()
        {
            this.sqlConnection.Close();
        }

    }
}
