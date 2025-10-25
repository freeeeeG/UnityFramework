using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public struct CellTag
{
    public string Name;
    public string Description;
    public List<float> Parameters;
}

[Serializable]
public struct CellData
{
    public int index;
    public Vector2Int position;
    public Vector2Int?[] haveSelfArray;
    public CellType cellType;
    public rangeType rangeType;
    public int range;
    public float deathRate;
    public List<CellTag> Tags;
    public int liveRoundNumber;
}

public static class CellsModelExpansion
{
    #region Cell Magic Methods
    public static (int x, int y) GetCellPosition(this CellsModel cellsModel, int index)
    {
        return (index % cellsModel.Width, index / cellsModel.Width);
    }

    public static int GetCellIndex(this CellsModel cellsModel, int x, int y)
    {
        return x * cellsModel.Height + y;
    }

    // 设置指定位置的CellData
    public static void SetCellData(this CellsModel cellsModel, int x, int y, CellData message)
    {
        if (cellsModel.IsValidPosition(x, y))
        {
            cellsModel.CellPositionList.Add(new Vector2Int(x, y));
            message.index = cellsModel.CellPositionList.Count - 1;
            cellsModel.CellDataArray[x * cellsModel.Height + y] = message;
        }
    }

    // 检查位置是否有效
    public static bool IsValidPosition(this CellsModel cellsModel, int x, int y)
    {
        return x >= 0 && x < cellsModel.Width && y >= 0 && y < cellsModel.Height;
    }

    // 获取指定位置的CellData
    public static CellData? GetCellData(this CellsModel cellsModel, int x, int y)
    {
        if (cellsModel.IsValidPosition(x, y))
        {
            return cellsModel.CellDataArray[x * cellsModel.Height + y];
        }
        return null;
    }

    // 清除指定位置
    public static void ClearCellData(this CellsModel cellsModel, int x, int y)
    {
        if (cellsModel.IsValidPosition(x, y))
        {
            cellsModel.CellDataArray[x * cellsModel.Height + y] = null;
            cellsModel.CellPositionList.Remove(new Vector2Int(x, y));
        }
    }

    #endregion
}

public class CellsModel : ModelBase<CellsModel>
{
    // 二维数组存储CellData，使用可空类型支持空位置
    public CellData?[] CellDataArray;
    public List<Vector2Int> CellPositionList;

    // 数组尺寸
    public int Width { get; private set; }
    public int Height { get; private set; }

    // 初始化二维数组
    public void InitializeArray()
    {
        Width = 8;
        Height = 8;
        CellDataArray = new CellData?[Width * Height];
        CellPositionList = new List<Vector2Int>();
    }

    // 自动扩容
    public void AutoExpansion()
    {
        int oldWidth = Width;
        int oldHeight = Height;
        Width *= 2;
        Height *= 2;
        CellData?[] newCellDatasArray = new CellData?[Width * Height];
        foreach (var cellData in CellDataArray)
        {
            if (cellData != null)
            {
                // 创建更新后的CellData，修改position
                CellData updatedData = cellData.Value;
                updatedData.position = new Vector2Int(
                    cellData.Value.position.x + oldWidth / 4,
                    cellData.Value.position.y + oldHeight / 4
                );
                foreach (var position in updatedData.haveSelfArray)
                {
                    if (position != null)
                    {
                        var positionValue = new Vector2Int(
                            position.Value.x + oldWidth / 4,
                            position.Value.y + oldHeight / 4
                        );
                        updatedData.haveSelfArray[position.Value.x * Height + position.Value.y] =
                            positionValue;
                    }
                }

                int newIndex = updatedData.position.x * Height + updatedData.position.y;
                newCellDatasArray[newIndex] = updatedData;
            }
        }
        CellDataArray = newCellDatasArray;
    }
}
