using _2DPixelShooterGame.DatabaseScripts;
using _2DPixelShooterGame.GameScreenScripts;
using _2DPixelShooterGame.OtherScripts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace _2DPixelShooterGame.GameScripts
{
    public class Player : BaseEntity
    {
        private string Player_ID;

        //Stats
        private int Ammo;
        private int Gold;
        
        //flags
        private bool goPressed = false;
        
        private Dictionary<Keys, bool> checkKey = new Dictionary<Keys, bool>();

        //Weapon
        private string Weapon_ID;
        private string Weapon_Name;
        private Projectile projectile;

        private Player()
        {
            Position = new Point(300, 300);
            speed = 2;
            delayThreshold = 20;
        }

        private static Player instance;

        public static void InitInstance(string PID)
        {
            instance = new Player();
            GameManager.Instance.SetPlayer(instance);
            instance.Player_ID = PID;
            instance.Weapon_ID = DatabaseController.Instance.GetCurrentWeaponID(instance.Player_ID);
            instance.Weapon_Name = DatabaseController.Instance.GetWeaponName(instance.Weapon_ID);
            instance.SetUpPlayer();
        }

        private void SetUpPlayer()
        {
            InitPlayerData();
            SetPlayerIdleImage(Direction.Front);
            SetEvents();
            InventoryScreen.Instance.ResetUI();
            UpgradeWeaponScreen.Instance.ResetUI();
        }

        private void InitPlayerData()
        {
            var PlayerInfo = DatabaseController.Instance.GetPlayerData(Player_ID);
            if (int.Parse(PlayerInfo[2]) <= 0)
            {
                DatabaseController.Instance.UpdatePlayerHP(Player_ID, 100);
                hp = 100;
            }
            else
            {
                hp = int.Parse(PlayerInfo[2]);
            }

            Ammo = int.Parse(PlayerInfo[3]);
            Gold = int.Parse(PlayerInfo[4]);
        }

        private void SetPlayerIdleImage(Direction direct)
        {
            this.currentImage = entityImages[$"{direct}Idle"];
            this.direction = direct;
            AnimateCurrentImageFrame();
        }

        private void SetPlayerMoveImage(Direction direct)
        {
            this.currentImage = entityImages[$"{direct}Walk"];
            this.direction = direct;
            AnimateCurrentImageFrame();
        }

        private void SetPlayerAttackImage(Direction direct, string Weapon_Name)
        {
            this.currentImage = entityImages[$"{direct}{Weapon_Name}"];
            this.direction = direct;
            AnimateCurrentImageFrame();
            isAttacking = true;
        }

        private void SetPlayerDeadImage(Direction direct)
        {
            this.currentImage = entityImages[$"{direct}Death"];
            this.direction = direct;
            AnimateCurrentImageFrame();
        }

        private void SetMovementProperties(Direction direct, bool pressed)
        {
            this.direction = direct;
            switch (direct)
            {
                case Direction.Front: goDown = pressed; break;
                case Direction.Back: goUp = pressed; break;
                case Direction.Right: goRight = pressed; break;
                case Direction.Left: goLeft = pressed; break;

            }

            goPressed = pressed;
        }

        private void SetEvents()
        {
            GameWindow.Current.KeyDown += Player_KeyDown;
            GameWindow.Current.KeyUp += Player_KeyUp;
            GameUI.Instance.gameCanvas.Paint += Player_Paint;
            GameUI.Instance.gameTimer.Elapsed += Player_Update;
        }

        //Events
        private void Player_KeyDown(object sender, KeyEventArgs e)
        {
            bool pressed = true;
            var temp = e.KeyCode;
            if (isDead)
            {
                return;
            }

            if (temp == Keys.Left)
            {
                if (currentImage != entityImages["LeftWalk"])
                {
                    SetMovementProperties(Direction.Left, pressed);
                    checkKey[temp] = true;
                    SetPlayerMoveImage(direction);
                }
            }

            if (temp == Keys.Right)
            {
                if (currentImage != entityImages["RightWalk"])
                {
                    SetMovementProperties(Direction.Right, pressed);
                    checkKey[temp] = true;
                    SetPlayerMoveImage(direction);
                }
            }

            if (temp == Keys.Up)
            {
                if (currentImage != entityImages["BackWalk"])
                {
                    SetMovementProperties(Direction.Back, pressed);
                    checkKey[temp] = true;
                    SetPlayerMoveImage(direction);
                }
            }

            if (temp == Keys.Down)
            {
                if (currentImage != entityImages["FrontWalk"])
                {
                    SetMovementProperties(Direction.Front, pressed);
                    checkKey[temp] = true;
                    SetPlayerMoveImage(direction);
                }
            }

            if (temp == Keys.A)
            {
                if (currentImage != entityImages[$"{direction}{GetWeaponName()}"])
                {
                    SetPlayerAttackImage(direction, GetWeaponName());
                    if (!GetWeaponName().Equals("Knife"))
                    {
                        if (Ammo > 0)
                        {
                            projectile = new Projectile(this);
                            DatabaseController.Instance.UpdatePlayerAmmo(Player_ID, -1);
                            UpdatePlayerStats();
                        }
                    }
                }
            }

            if (temp == Keys.U && !checkKey.ContainsValue(true))
            {
                if (!UpgradeWeaponScreen.Instance.isSetUp)
                    UpgradeWeaponScreen.Instance.SetUp();
                if (!UpgradeWeaponScreen.Instance.isOpenning())
                {
                    GameUI.Instance.gameTimer.Stop();
                    UpgradeWeaponScreen.Instance.DoOpen();
                }
            }

            if (temp == Keys.S && !checkKey.ContainsValue(true))
            {
                if (!ShopItemScreen.Instance.isSetUp)
                    ShopItemScreen.Instance.SetUp();
                if (!ShopItemScreen.Instance.isOpenning())
                {
                    GameUI.Instance.gameTimer.Stop();
                    ShopItemScreen.Instance.DoOpen();
                }
            }

            if (temp == Keys.I && !checkKey.ContainsValue(true))
            {
                if (!InventoryScreen.Instance.isSetUp)
                    InventoryScreen.Instance.SetUp();
                if (!InventoryScreen.Instance.isOpenning())
                {
                    GameUI.Instance.gameTimer.Stop();
                    InventoryScreen.Instance.DoOpen();
                }
            }

            if (temp == Keys.Escape && !checkKey.ContainsValue(true))
            {
                if (!PauseScreen.Instance.isOpenning())
                {
                    GameUI.Instance.gameTimer.Stop();
                    PauseScreen.Instance.DoOpen();
                }
            }
        }

        private void Player_KeyUp(object sender, KeyEventArgs e)
        {
            bool pressed = false;
            var temp = e.KeyCode;
            if (isDead)
            {
                return;
            }

            if (temp == Keys.Left)
            {
                HandleKeyUp(temp, Direction.Left);
            }
            
            if (temp == Keys.Right)
            {
                HandleKeyUp(temp, Direction.Right);
            }

            if (temp == Keys.Up)
            {
                HandleKeyUp(temp, Direction.Back);
            }

            if (temp == Keys.Down)
            {
                HandleKeyUp(temp, Direction.Front);
            }

            if (temp == Keys.A)
            {
                isAttacking = false;
                currentFrame = 0;
                if (currentImage != entityImages[$"{direction}Idle"])
                {
                    SetPlayerIdleImage(direction);
                }
            }
        }

        private void HandleKeyUp(Keys temp, Direction dir)
        {
            SetMovementProperties(dir, false);
            checkKey[temp] = false;
            if (!checkKey.ContainsValue(true))
                SetPlayerIdleImage(direction);
        }

        private void Player_Paint(object sender, PaintEventArgs e)
        {
            if (!isDead)
            {
                e.Graphics.DrawImage(currentImage, Position.X, Position.Y, currentImage.Width, currentImage.Height);
                e.Graphics.DrawRectangle(new Pen(Color.SaddleBrown, 3), PlayerHPBar(0));
                e.Graphics.DrawRectangle(new Pen(Color.Green, 1), GetHitBox());
                e.Graphics.FillRectangle(new SolidBrush(Color.Green), PlayerHPBar(1));
            }
        }

        private void Player_Update(object sender, ElapsedEventArgs e)
        {
            UpdateImageAnimator();
            UpdatePlayerCoordination();
            CheckDead();
        }

        //UI
        private Rectangle PlayerHPBar(int type)
        {
            if (type == 1)
            {
                return new Rectangle(Position.X, Position.Y - currentImage.Height / 2,
                    currentImage.Width - ((currentImage.Width - hp * currentImage.Width / 100)), 5);
            }
            else
            {
                return new Rectangle(Position.X, Position.Y - currentImage.Height / 2, currentImage.Width, 5);
            }
        }

        //getters

        public int GetAmmo()
        {
            return Ammo;
        }

        public int GetGold()
        {
            return Gold;
        }

        public string GetPlayerID()
        {
            return Player_ID;
        }

        public string GetPlayerName()
        {
            return DatabaseController.Instance.GetPlayerName(Player_ID);
        }

        public string GetPlayerCreatedAt()
        {
            return DatabaseController.Instance.GetPlayerCreateTime(Player_ID);
        }

        public string GetWeaponID()
        {
            return Weapon_ID;
        }

        public string GetWeaponName()
        {
            return Weapon_Name;
        }

        public int GetWeaponDamage()
        {
            return DatabaseController.Instance.GetWeaponDamage(Weapon_ID);
        }

        //Behaviours
        public void GainTemporarySpeedBoost()
        {
            speed++;
        }

        private void PlayerDead()
        {
            if (isZeroHp)
            {
                if (isDead == false)
                {
                    FrameDimension dimensions = new FrameDimension(currentImage.FrameDimensionsList[0]);
                    totalFrame = currentImage.GetFrameCount(dimensions);
                    if (currentFrame < totalFrame)
                    {
                        currentImage.SelectActiveFrame(dimensions, (int)currentFrame);
                        countToDelay++;
                        if (countToDelay > 5)
                        {
                            currentFrame += 1;
                            countToDelay = 0;
                        }
                    }

                    if (currentFrame == totalFrame)
                    {
                        countToDelay++;
                        if (countToDelay > delayThreshold)
                        {
                            isDead = true;
                            ClearData();
                            GameUI.Instance.gameTimer.Stop();
                            GameManager.Instance.mobWave.ClearMobs();
                            if (!FailScreen.Instance.isOpen())
                            {
                                FailScreen.Instance.DoOpen();
                            }

                            countToDelay = 0;
                        }
                    }
                }
            }
        }

        public void ClearData()
        {
            GameWindow.Current.KeyDown -= Player_KeyDown;
            GameWindow.Current.KeyUp -= Player_KeyUp;
            GameUI.Instance.gameCanvas.Paint -= Player_Paint;
            GameUI.Instance.gameTimer.Elapsed -= Player_Update;
            //playerImages.Clear();
        }


        private void UpdateImageAnimator()
        {
            if (!isDead)
            {
                ImageAnimator.UpdateFrames(currentImage);
            }
        }

        private void UpdatePlayerCoordination()
        {
            if (!isZeroHp)
            {
                if (goLeft)
                {
                    if (Position.X > 0)
                    {
                        Position.X -= speed;
                    }
                }

                if (goRight)
                {
                    if (Position.X + currentImage.Width < 1024)
                    {
                        Position.X += speed;
                    }
                }

                if (goUp)
                {
                    if (Position.Y > 0)
                    {
                        Position.Y -= speed;
                    }
                }

                if (goDown)
                {
                    if (Position.Y + currentImage.Height < 600)
                    {
                        Position.Y += speed;
                    }
                }
            }
        }

        public void UpdatePlayerStats()
        {
            var tb = DatabaseController.Instance.DataSet.Tables["PLAYERS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["PLAYER_ID"] };
            DataRow row = tb.Rows.Find(Player_ID);
            if (row != null)
            {
                this.hp = (int)row["HP"];
                this.Gold = (int)row["Gold"];
                this.Ammo = (int)row["Ammo"];
            }
        }

        public void UpdatePlayerWeapon()
        {
            this.Weapon_ID = DatabaseController.Instance.GetCurrentWeaponID(Player_ID);
            this.Weapon_Name = DatabaseController.Instance.GetWeaponName(Weapon_ID);
        }

        public void CheckDead()
        {
            if (hp <= 0)
            {
                isZeroHp = true;
                SetPlayerDeadImage(direction);
                PlayerDead();
            }
        }
    }
}
