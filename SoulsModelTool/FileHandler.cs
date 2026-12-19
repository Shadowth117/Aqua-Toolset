using AquaModelLibrary.Core.BluePoint;
using AquaModelLibrary.Core.FromSoft;
using AquaModelLibrary.Core.General;
using AquaModelLibrary.Core.ToolUX;
using AquaModelLibrary.Data.BluePoint.CTXR;
using System;
using System.Collections.Generic;
using System.IO;

namespace SoulsModelTool
{
    public static class FileHandler
    {
        public static bool fbxPerAnimDeSR = false;
        public static void ConvertBluepointModel(string file, List<string> caniFiles)
        {
            if(fbxPerAnimDeSR)
            {
                BluePointConvert.ConvertCMDLCMSH(file, caniFiles);
            } else
            {
                BluePointConvert.ConvertCMDLCMSHPerAnim(file, caniFiles);
            }
        }

        public static void ConvertDDSToCTXR(string[] fileNames)
        {
            foreach(var file in fileNames)
            {
                switch(Path.GetExtension(file).ToLower())
                {
                    case ".dds":
                        CTXR.ConvertDDSToCTXR_CTXC(file, file.Replace(".dds", ".ctxr"));
                        break;
                    default: //Ignore non dds files
                        break;
                }
            }
        }

        public static void ConvertFileSMT(string[] FileNames)
        {
            List<string> caniFiles = new List<string>();
            List<string> cmdlFiles = new List<string>();
            foreach (var file in FileNames)
            {
                string ext = Path.GetExtension(file);
                switch(ext.ToLower())
                {
                    case ".cani":
                        caniFiles.Add(file);
                        break;
                    case ".cmsh":
                    case ".cmdl":
                        cmdlFiles.Add(file);
                        break;
                    case ".ctxr":
                        BluePointConvert.ConvertCTXR(file);
                        break;
                    default:
                        SoulsConvert.ConvertFile(file);
                        break;
                }
            }
            foreach(var file in cmdlFiles)
            {
                ConvertBluepointModel(file, caniFiles);
            }
        }

        public static void SetSMTSettings(SMTSetting smtSetting)
        {
            SoulsConvert.useMetaData = smtSetting.useMetaData;
            SoulsConvert.mirrorType = smtSetting.mirrorType;
            SoulsConvert.applyMaterialNamesToMesh = smtSetting.applyMaterialNamesToMesh;
            SoulsConvert.transformMesh = smtSetting.transformMesh;
            SoulsConvert.extractUnreferencedMapData = smtSetting.extractUnreferencedMapData;
            SoulsConvert.game = smtSetting.soulsGame;
            SoulsConvert.separateMSBDumpByModel = smtSetting.separateMSBDumpByModel;
            SoulsConvert.addFBXRootNode = smtSetting.addFBXRootNode;
            SoulsConvert.exportFormat = smtSetting.exportFormat;
            SoulsConvert.coordSystem = smtSetting.coordSystem;
            SoulsConvert.addFlverDummies = smtSetting.addFlverDummies;
            SoulsConvert.parentDummiesToAttachNodes = smtSetting.parentDummiesToAttachNodes;
            SoulsConvert.addTangentData = smtSetting.addTangentData;
            BluePointConvert.convertOnlyTopModel = smtSetting.oneModelDeSR;
            FileHandler.fbxPerAnimDeSR = smtSetting.combineAnimsDeSR;
        }

        public static void ApplyModelImporterSettings(MainSetting mainSetting)
        {
            if (Int32.TryParse(mainSetting.customScaleSelection, out int selection))
            {
                switch (selection)
                {
                    case 2:
                    case 1:
                    case 0:
                        AssimpModelImporter.scaleHandling = (AssimpModelImporter.ScaleHandling)selection;
                        break;
                    default:
                        AssimpModelImporter.scaleHandling = AssimpModelImporter.ScaleHandling.NoScaling;
                        break;
                }
            }
            if (Double.TryParse(mainSetting.customScaleValue, out double result))
            {
                AssimpModelImporter.customScale = result;
            }
            else
            {
                AssimpModelImporter.customScale = 1;
            }
        }
    }
}
