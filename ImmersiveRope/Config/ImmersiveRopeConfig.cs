using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Vintagestory.API;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.Util;

namespace ImmersiveRope.Config
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ImmersiveRopeConfig
    {
        [JsonProperty]
        public Dictionary<string, int> fiberSources = new Dictionary<string, int>
        {
            { "game:drygrass", 2 },
            { "game:thatch", 4 },
            { "game:cattailtops", 10 },
            { "game:flaxfibers", 2 },
            { "game:flaxtwine", 8 },
            { "game:wildvine-section-north", 15 },
            { "primitivesurvival:cordage", 16 },
            { "floralzonescentralaustralianregion:triodiascariosabundle", 10 },
            { "floralzonescosmopolitanregion:bolboschoenusmaritimusbundle", 10 },
            { "floralzonescosmopolitanregion:coconuthusk", 10 },
            { "floralzoneseastasiaticregion:palmleaf-trachycarpusfortunei", 15 },
            { "floralzonesneozeylandicregion:phormiumtenaxbundle", 10 }
        };

        [JsonProperty]
        private int secondsPerAction = 1;
        [JsonProperty]
        private int totalSectionsPerRope = 16;
        [JsonProperty]
        public bool disableVannilaRopeRecipes = false;

        private int[] possibleTotalSections = { 4, 8, 16, 32 };
        public int SecondsPerAction
        {
            get 
            { 
                if (secondsPerAction <= 0 && secondsPerAction > 10) secondsPerAction = 1;
                return secondsPerAction;
            }
            set
            {
                secondsPerAction = value;
            }
        }

        public int TotalSectionsPerRope
        {
            get
            {
                if (!possibleTotalSections.Contains(totalSectionsPerRope)) totalSectionsPerRope = 16;
                return totalSectionsPerRope;
            }
            set
            {
                totalSectionsPerRope = value;
            }
        }

        public const string UnfinishedRopeBlockInteractions = "immersiverope:unfinishedRopeBlockInteractions";
        public const string BlockHelpAddFiber = "immersiverope:blockhelp-unfinishedrope-addfiber";
        public const string BlockHelpAddFiberX5 = "immersiverope:blockhelp-unfinishedrope-addfiberx5";
        public const string BlockHelpBraidRope = "immersiverope:blockhelp-unfinishedrope-braidrope";

        public const string BlockHelpBeginRopeCraft = "immersiverope:blockhelp-loosestone-beginropecrafting";

        public const string IngammeErrorInvalidFiber = "immersiverope:error-invalidfibersource";
        public const string IngameErrorEmptyHands = "immersiverope:error-notemptyhanded";
        public const string IngameErrorNotEnoughFiber = "immersiverope:error-notenoughfiber";

        public const string CachedFiberSources = "immersiverope:fiberSources";
        public const string LooseStonePatches = "immersiverope:looseStonePatches";

        public const string WorldConfig_SecondsPerAction = "immersiverope:secondsPerAction";
        public const string WorldConfig_TotalSectionsPerRope = "immersiverope:totalSectionsPerRope";
        public const string WorldConfig_DisableVannilaRopeRecipes = "immersiverope:disableVannilaRopeRecipes";
        public const string WorldConfig_FiberSourcesDict = "immersiverope:fiberSourcesDict";
    }
}
