using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityFramework.Core.Modules;

public class CellsModule : DefaultModule
{
    public override string ModuleName => "CellsModule";
    public override int Priority => 1;
    public override void Initialize()
    {
        CellsModel.Instance.InitializeArray();
    }
    public override void Destroy()
    {
        CellsModel.Instance.Dispose();
    }
}
