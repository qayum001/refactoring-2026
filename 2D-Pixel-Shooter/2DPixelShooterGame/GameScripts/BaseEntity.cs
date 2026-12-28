using System.Drawing.Imaging;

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
    
    protected Image currentImage;
    protected Dictionary<string, Image> entityImages;
    
    protected static string ConvertIntToDirectString(int direct)
    {
        return direct switch
        {
            0 => "Front",
            1 => "Back",
            2 => "Right",
            3 => "Left",
            _ => "Unknow"
        };
    }
    
    public Point GetCoordination()
    {
        return Position;
    }
    
    public bool IsDead() => isDead;
    
    public Rectangle GetHitBox()
    {
        return isZeroHp 
            ? new Rectangle(0, 0, 0, 0) 
            : new Rectangle(Position.X, Position.Y, currentImage.Width, currentImage.Height);
    }

    public int GetHp() => hp;
    
    protected void AnimateCurrentImageFrame()
    {
        if (isDead) return;
        FrameDimension dimension = new FrameDimension(currentImage.FrameDimensionsList[0]);
        totalFrame = currentImage.GetFrameCount(dimension);
        ImageAnimator.Animate(currentImage, GameUI.Instance.FrameChangedUpdate);
    }
}