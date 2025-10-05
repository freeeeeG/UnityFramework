using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public struct CellData
{
    CellType cellType;
    rangeType rangeType;
    int range;
    float deathRate;
    int liveRoundNumber;
}

[Serializable]
public struct CellMessage
{
    public CellData cellData;
    public Vector2Int position;
    public List<Vector2Int> haveSelfHashSet;
}

public class CellsModel : ModelBase<CellsModel>
{
    // 二维数组存储CellMessage，使用可空类型支持空位置
    public CellMessage?[] cellMessagesArray;

    // 数组尺寸
    public int Width { get; private set; }
    public int Height { get; private set; }

    // 初始化二维数组
    public void InitializeArray()
    {
        Width = 10;
        Height = 10;
        cellMessagesArray = new CellMessage?[Width * Height];
    }

    // 自动扩容
    public void AutoExpansion()
    {
        int oldWidth = Width;
        int oldHeight = Height;
        Width *= 2;
        Height *= 2;
        CellMessage?[] newCellMessagesArray = new CellMessage?[Width * Height];
        foreach (var cellMessage in cellMessagesArray)
        {
            if (cellMessage != null)
            {
                newCellMessagesArray[
                    cellMessage.Value.position.x
                        + oldWidth / 2 * Height
                        + cellMessage.Value.position.y
                        + oldHeight / 2 * Height
                ] = cellMessage;
            }
        }
        cellMessagesArray = newCellMessagesArray.ToArray();
    }

    // 设置指定位置的CellMessage
    public void SetCellMessage(int x, int y, CellMessage message)
    {
        if (IsValidPosition(x, y))
        {
            cellMessagesArray[x * Height + y] = message;
        }
    }

    // 获取指定位置的CellMessage
    public CellMessage? GetCellMessage(int x, int y)
    {
        if (IsValidPosition(x, y))
        {
            return cellMessagesArray[x * Height + y];
        }
        return null;
    }

    // 检查位置是否有效
    private bool IsValidPosition(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }

    // 清除指定位置
    public void ClearCellMessage(int x, int y)
    {
        if (IsValidPosition(x, y))
        {
            cellMessagesArray[x * Height + y] = null;
        }
    }
}
