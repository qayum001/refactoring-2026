using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2DPixelShooterGame.GameScripts
{
    public class EliteMob : Mob
    {
        private Projectile projectile;
        public EliteMob(string name, int x, int y, int hp, int strength, int speed, int gold)
        {
            this.Name = name;
            this.goldBonus = gold;
            SetUpStats(x, y, hp, strength, speed);
            SetUp();
        }
        public Rectangle AttackRangeX()
        {
            if (!isZeroHp)
            {
                return new Rectangle(0, Position.Y + 5, 1024, 50);
            }
            else
            {
                return new Rectangle(0, 0, 0, 0);
            }
        }
        public Rectangle AttackRangeY()
        {
            if (!isZeroHp)
            {
                return new Rectangle(Position.X + 5, 0, 50, 600);
            }
            else
            {
                return new Rectangle(0, 0, 0, 0);
            }
        }
        public Rectangle DodgeBox()
        {
            if (!isZeroHp)
            {
                return new Rectangle(Position.X - currentImage.Width * 2, Position.Y - currentImage.Height * 2, currentImage.Width * 5, currentImage.Height * 5);
            }
            else
            {
                return new Rectangle(0, 0, 0, 0);
            }
        }
        public override void DetectPlayer()
        {
            if (AttackRangeY().IntersectsWith(GameManager.Instance.P.GetHitBox()))
            {
                if (directNum != 0 || directNum != 1)
                {
                    directNum = Position.Y > GameManager.Instance.P.GetCoordination().Y ? 1 : 0;
                }
                isAttacking = true;
            }
            else if (AttackRangeX().IntersectsWith(GameManager.Instance.P.GetHitBox()))
            {
                if (directNum != 2 || directNum != 3)
                {
                    directNum = Position.X > GameManager.Instance.P.GetCoordination().X ? 3 : 2;
                }
                isAttacking = true;
            }
            else
            {
                isAttacking = false;
            }
        }
        public override void MoveToPlayer()
        {
            if (!isAttacking)
            {
                if (!DodgeBox().IntersectsWith(GameManager.Instance.P.GetHitBox()))
                {
                    if (!AttackRangeX().IntersectsWith(GameManager.Instance.P.GetHitBox()) && GameManager.Instance.P.GetCoordination().Y > Position.Y)
                    {
                        directNum = 0;
                        Position.Y += speed;
                        goDown = true;
                        goUp = false;
                        goLeft = false;
                        goRight = false;
                    }
                    if (!AttackRangeY().IntersectsWith(GameManager.Instance.P.GetHitBox()) && GameManager.Instance.P.GetCoordination().X > Position.X)
                    {
                        directNum = 2;
                        Position.X += speed;
                        goRight = true;
                        goLeft = false;
                        goDown = false;
                        goUp = false;
                    }
                    if (!AttackRangeX().IntersectsWith(GameManager.Instance.P.GetHitBox()) && GameManager.Instance.P.GetCoordination().Y < Position.Y)
                    {
                        directNum = 1;
                        Position.Y -= speed;
                        goUp = true;
                        goDown = false;
                        goLeft = false;
                        goRight = false;
                    }
                    if (!AttackRangeY().IntersectsWith(GameManager.Instance.P.GetHitBox()) && GameManager.Instance.P.GetCoordination().X < Position.X)
                    {
                        directNum = 3;
                        Position.X -= speed;
                        goLeft = true;
                        goRight = false;
                        goDown = false;
                        goUp = false;
                    }
                }
                if (DodgeBox().IntersectsWith(GameManager.Instance.P.GetHitBox()) && GameManager.Instance.P.GetCoordination().Y < Position.Y)
                {
                    Position.Y += speed;
                    directNum = 0;
                    goDown = true;
                    goUp = false;
                    goLeft = false;
                    goRight = false;
                }
                if (DodgeBox().IntersectsWith(GameManager.Instance.P.GetHitBox()) && GameManager.Instance.P.GetCoordination().Y > Position.Y)
                {
                    Position.Y -= speed;
                    directNum = 1;
                    goUp = true;
                    goDown = false;
                    goLeft = false;
                    goRight = false;
                }


                if (DodgeBox().IntersectsWith(GameManager.Instance.P.GetHitBox()) && GameManager.Instance.P.GetCoordination().X < Position.X)
                {
                    Position.X += speed;
                    directNum = 2;
                    goRight = true;
                    goLeft = false;
                    goDown = false;
                    goUp = false;
                }
                MobMove();
            }
        }
        public override void MobAttack()
        {
            base.MobAttack();
            if (isAttacking)
            {
                projectile = new Projectile(this);
            }
        }

        public override void AttackPlayer()
        {
            if (!isZeroHp && !isDead)
            {
                if (isAttacking)
                {
                    countToDelay++;
                    if (countToDelay >= delayThreshold)
                    {
                        MobAttack();
                        countToDelay = 0;
                    }
                }
            }
        }
        public string GetWeaponName()
        {
            return "Wand";
        }
    }
}
