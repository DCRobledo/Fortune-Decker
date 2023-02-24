using UnityEngine;

public interface IBulletTimeService
{
    public void EnterBulletTime(bool showUI = false);

    public void ExitBulletTime();

    public Vector3 GetBulletTimeTooltipPosition();
}
