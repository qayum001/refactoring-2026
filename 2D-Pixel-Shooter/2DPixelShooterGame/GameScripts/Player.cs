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
        private int Ammo;
        private int Gold;
        private Dictionary<Keys, bool> checkKey = new Dictionary<Keys, bool>();
        private string Weapon_ID;
        private string Weapon_Name;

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
            if (isDead) return;

            var key = e.KeyCode;
            switch (key)
            {
                case Keys.Left:
                    HandleMoveKeyDown(key, Direction.Left);
                    return;
                case Keys.Right:
                    HandleMoveKeyDown(key, Direction.Right);
                    return;
                case Keys.Up:
                    HandleMoveKeyDown(key, Direction.Back);
                    return;
                case Keys.Down:
                    HandleMoveKeyDown(key, Direction.Front);
                    return;
                case Keys.A:
                    HandleAttackKeyDown();
                    return;
            }

            if (!checkKey.ContainsValue(true))
                HandleMenuKeyDown(key);
        }

        private void HandleMoveKeyDown(Keys key, Direction dir)
        {
            if (currentImage == entityImages[$"{dir}Walk"]) return;
            SetMovementProperties(dir, true);
            checkKey[key] = true;
            SetPlayerMoveImage(direction);
        }

        private void HandleAttackKeyDown()
        {
            if (currentImage == entityImages[$"{direction}{GetWeaponName()}"])
                return;

            SetPlayerAttackImage(direction, GetWeaponName());
            if (GetWeaponName().Equals("Knife") || Ammo <= 0) return;
            DatabaseController.Instance.UpdatePlayerAmmo(Player_ID, -1);
            UpdatePlayerStats();
        }

        private static void HandleMenuKeyDown(Keys key)
        {
            switch (key)
            {
                case Keys.U:
                    if (!UpgradeWeaponScreen.Instance.isSetUp) UpgradeWeaponScreen.Instance.SetUp();
                    if (UpgradeWeaponScreen.Instance.isOpenning()) return;
                    UpgradeWeaponScreen.Instance.DoOpen();
                    break;
                case Keys.S:
                    if (!ShopItemScreen.Instance.isSetUp) ShopItemScreen.Instance.SetUp();
                    if (ShopItemScreen.Instance.isOpenning()) return;
                    ShopItemScreen.Instance.DoOpen();
                    break;
                case Keys.I:
                    if (!InventoryScreen.Instance.isSetUp) InventoryScreen.Instance.SetUp();
                    if (InventoryScreen.Instance.isOpenning()) return;
                    InventoryScreen.Instance.DoOpen();
                    break;
                case Keys.Escape:
                    if (PauseScreen.Instance.isOpenning()) return;
                    PauseScreen.Instance.DoOpen();
                    break;
                default:
                    return;
            }

            GameUI.Instance.gameTimer.Stop();
        }

        private void Player_KeyUp(object sender, KeyEventArgs e)
        {
            if (isDead) return;

            var key = e.KeyCode;
            switch (key)
            {
                case Keys.Left:
                    HandleKeyUp(key, Direction.Left);
                    break;
                case Keys.Right:
                    HandleKeyUp(key, Direction.Right);
                    break;
                case Keys.Up:
                    HandleKeyUp(key, Direction.Back);
                    break;
                case Keys.Down:
                    HandleKeyUp(key, Direction.Front);
                    break;
                case Keys.A:
                    isAttacking = false;
                    currentFrame = 0;
                    if (currentImage != entityImages[$"{direction}Idle"])
                    {
                        SetPlayerIdleImage(direction);
                    }
                    break;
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
            if (isDead) return;

            ImageAnimator.UpdateFrames(currentImage);
            UpdatePlayerCoordination();

            if (hp <= 0)
            {
                isZeroHp = true;
                SetPlayerDeadImage(direction);
                PlayerDead();
            }
        }
        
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
        
        public int GetAmmo() => Ammo;

        public int GetGold() => Gold;

        public string GetPlayerID() => Player_ID;

        public string GetPlayerName() => DatabaseController.Instance.GetPlayerName(Player_ID);

        public string GetPlayerCreatedAt() => DatabaseController.Instance.GetPlayerCreateTime(Player_ID);

        public string GetWeaponID() => Weapon_ID;

        public string GetWeaponName() => Weapon_Name;

        public int GetWeaponDamage() => DatabaseController.Instance.GetWeaponDamage(Weapon_ID);
        
        public void GainTemporarySpeedBoost()
        {
            speed++;
        }

        private void PlayerDead()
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

            if (currentFrame != totalFrame) return;
            countToDelay++;
            if (countToDelay <= delayThreshold) return;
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

        public void ClearData()
        {
            GameWindow.Current.KeyDown -= Player_KeyDown;
            GameWindow.Current.KeyUp -= Player_KeyUp;
            GameUI.Instance.gameCanvas.Paint -= Player_Paint;
            GameUI.Instance.gameTimer.Elapsed -= Player_Update;
        }

        private void UpdatePlayerCoordination()
        {
            if (isZeroHp) return;

            if (goLeft && Position.X > 0)
                Position.X -= speed;

            if (goRight && Position.X + currentImage.Width < 1024)
                Position.X += speed;

            if (goUp && Position.Y > 0)
                Position.Y -= speed;

            if (goDown && Position.Y + currentImage.Height < 600)
                Position.Y += speed;
        }

        public void UpdatePlayerStats()
        {
            var tb = DatabaseController.Instance.DataSet.Tables["PLAYERS"];
            tb.PrimaryKey = new DataColumn[] { tb.Columns["PLAYER_ID"] };
            DataRow row = tb.Rows.Find(Player_ID);
            if (row == null) return;
            this.hp = (int)row["HP"];
            this.Gold = (int)row["Gold"];
            this.Ammo = (int)row["Ammo"];
        }

        public void UpdatePlayerWeapon()
        {
            this.Weapon_ID = DatabaseController.Instance.GetCurrentWeaponID(Player_ID);
            this.Weapon_Name = DatabaseController.Instance.GetWeaponName(Weapon_ID);
        }
    }
}
