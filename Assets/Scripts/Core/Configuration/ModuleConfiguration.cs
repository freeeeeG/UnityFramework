using UnityEngine;
using UnityFramework.Core.Interfaces;

namespace UnityFramework.Core.Configuration
{
    /// <summary>
    /// 默认模块配置
    /// </summary>
    [System.Serializable]
    public class DefaultModuleConfiguration : IModuleConfiguration
    {
        [SerializeField]
        private bool _enableDefaultModules = true;

        [SerializeField]
        private bool _enableFeatureModules = true;

        [SerializeField]
        private string[] _enabledFeatureTags = new string[0];

        [SerializeField]
        private string[] _disabledFeatureTags = new string[0];

        [SerializeField]
        private ModuleLoadStrategy _loadStrategy = ModuleLoadStrategy.AutoDiscover;

        public bool EnableDefaultModules => _enableDefaultModules;
        public bool EnableFeatureModules => _enableFeatureModules;
        public string[] EnabledFeatureTags => _enabledFeatureTags;
        public string[] DisabledFeatureTags => _disabledFeatureTags;
        public ModuleLoadStrategy LoadStrategy => _loadStrategy;
    }
}
