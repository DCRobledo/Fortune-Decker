using UnityEngine;

public interface IBulletTimeService
{
    public void EnterBulletTime();

    public void ExitBulletTime();

    public Vector3 GetBulletTimeTooltipPosition();

    public bool IsBulletTimeOn();
}
