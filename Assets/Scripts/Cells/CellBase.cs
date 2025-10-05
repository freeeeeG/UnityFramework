using System.Collections.Generic;
using UnityEngine;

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

public class CellBase : MonoBehaviour
{
    CellData cellData;

    #region 生命周期

    public virtual void Initialize(CellData cellData)
    {
        this.cellData = cellData;
    }
    #endregion
}
