namespace _2DPixelShooterGame.GameScripts;

public class BaseEntity
{
    protected int hp;
    protected int speed;
    protected int directNum;
    protected Point Position; 
    protected bool goUp, goDown, goLeft, goRight;
    protected int totalFrame = 0;
    protected int currentFrame = 0;
    protected int countToDelay = 0;
    protected int delayThreshold = 0;
    protected bool isDead, isZeroHp, isAttacking;
}