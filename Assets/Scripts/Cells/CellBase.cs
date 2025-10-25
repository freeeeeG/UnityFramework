using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum CellType
{
    Normal,
    Boss,
}

public enum rangeType
{
    Circle,
    Square,
    Star,
}

public interface ICell
{
    public void Initialize();
    public void Update();
    public void Destroy();
    public void OnClick();
}

public abstract class CellBase : ICell
{
    #region 生命周期

    public abstract void Initialize();

    public abstract void Update();

    public abstract void Destroy();

    #endregion
    public abstract void OnClick();
}


public class Cell : CellBase
{
    public override void Initialize()
    {
    }

    public override void Update()
    {
    }

    public override void Destroy()
    {
    }

    public override void OnClick()
    {
    }
}

