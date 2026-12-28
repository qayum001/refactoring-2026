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
            : base(name, x, y, hp, strength, speed, gold) { }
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
            if (AttackRangeY().IntersectsWith(GameManager.P.GetHitBox()))
            {
                if (direction != Direction.Front || direction != Direction.Back)
                {
                    direction = Position.Y > GameManager.P.GetCoordination().Y ? Direction.Back : Direction.Front;
                }
                isAttacking = true;
            }
            else if (AttackRangeX().IntersectsWith(GameManager.P.GetHitBox()))
            {
                if (direction != Direction.Right || direction != Direction.Left)
                {
                    direction = Position.X > GameManager.P.GetCoordination().X ? Direction.Left : Direction.Right;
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
                if (!DodgeBox().IntersectsWith(GameManager.P.GetHitBox()))
                {
                    if (!AttackRangeX().IntersectsWith(GameManager.P.GetHitBox()) && GameManager.P.GetCoordination().Y > Position.Y)
                    {
                        direction = Direction.Front;
                        Position.Y += speed;
                        goDown = true;
                        goUp = false;
                        goLeft = false;
                        goRight = false;
                    }
                    if (!AttackRangeY().IntersectsWith(GameManager.P.GetHitBox()) && GameManager.P.GetCoordination().X > Position.X)
                    {
                        direction = Direction.Right;
                        Position.X += speed;
                        goRight = true;
                        goLeft = false;
                        goDown = false;
                        goUp = false;
                    }
                    if (!AttackRangeX().IntersectsWith(GameManager.P.GetHitBox()) && GameManager.P.GetCoordination().Y < Position.Y)
                    {
                        direction = Direction.Back;
                        Position.Y -= speed;
                        goUp = true;
                        goDown = false;
                        goLeft = false;
                        goRight = false;
                    }
                    if (!AttackRangeY().IntersectsWith(GameManager.P.GetHitBox()) && GameManager.P.GetCoordination().X < Position.X)
                    {
                        direction = Direction.Left;
                        Position.X -= speed;
                        goLeft = true;
                        goRight = false;
                        goDown = false;
                        goUp = false;
                    }
                }
                if (DodgeBox().IntersectsWith(GameManager.P.GetHitBox()) && GameManager.P.GetCoordination().Y < Position.Y)
                {
                    Position.Y += speed;
                    direction = Direction.Front;
                    goDown = true;
                    goUp = false;
                    goLeft = false;
                    goRight = false;
                }
                if (DodgeBox().IntersectsWith(GameManager.P.GetHitBox()) && GameManager.P.GetCoordination().Y > Position.Y)
                {
                    Position.Y -= speed;
                    direction = Direction.Back;
                    goUp = true;
                    goDown = false;
                    goLeft = false;
                    goRight = false;
                }


                if (DodgeBox().IntersectsWith(GameManager.P.GetHitBox()) && GameManager.P.GetCoordination().X < Position.X)
                {
                    Position.X += speed;
                    direction = Direction.Right;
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
