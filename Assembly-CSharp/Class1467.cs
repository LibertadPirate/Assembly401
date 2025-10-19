using System;
using System.IO;
using EFT;
using UnityEngine;

// Token: 0x0200120D RID: 4621
public abstract class Class1467
{
	// Token: 0x060090FE RID: 37118 RVA: 0x001D9100 File Offset: 0x001D7300
	public static string smethod_0()
	{
		return SystemInfo.deviceUniqueIdentifier;
	}

	// Token: 0x060090FF RID: 37119 RVA: 0x004B03D8 File Offset: 0x004AE5D8
	public static HardwareDescriptionClass smethod_1()
	{
		return new HardwareDescriptionClass
		{
			deviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier,
			systemMemorySize = SystemInfo.systemMemorySize,
			graphicsDeviceID = SystemInfo.graphicsDeviceID,
			graphicsDeviceName = SystemInfo.graphicsDeviceName,
			graphicsDeviceType = SystemInfo.graphicsDeviceType.ToString(),
			graphicsDeviceVendor = SystemInfo.graphicsDeviceVendor,
			graphicsDeviceVendorID = SystemInfo.graphicsDeviceVendorID,
			graphicsDeviceVersion = SystemInfo.graphicsDeviceVersion,
			graphicsMemorySize = SystemInfo.graphicsMemorySize,
			graphicsMultiThreaded = SystemInfo.graphicsMultiThreaded,
			graphicsShaderLevel = SystemInfo.graphicsShaderLevel,
			operatingSystem = SystemInfo.operatingSystem,
			processorCount = SystemInfo.processorCount,
			processorFrequency = SystemInfo.processorFrequency,
			processorType = SystemInfo.processorType,
			driveType = Class1467.smethod_3(),
			swapDriveType = Class1467.smethod_5()
		};
	}

	// Token: 0x06009100 RID: 37120 RVA: 0x004B04B4 File Offset: 0x004AE6B4
	public static GClass2293 smethod_2()
	{
		return new GClass2293
		{
			deviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier,
			systemMemorySize = SystemInfo.systemMemorySize,
			operatingSystem = SystemInfo.operatingSystem,
			processorCount = SystemInfo.processorCount,
			processorFrequency = SystemInfo.processorFrequency,
			processorType = SystemInfo.processorType,
			driveType = Class1467.smethod_3(),
			swapDriveType = Class1467.smethod_5()
		};
	}

	// Token: 0x06009101 RID: 37121 RVA: 0x001D9107 File Offset: 0x001D7307
	public static EDriveType smethod_3()
	{
		return Class1467.smethod_4(Path.GetPathRoot(Application.dataPath));
	}

	// Token: 0x06009102 RID: 37122 RVA: 0x004B0520 File Offset: 0x004AE720
	public static EDriveType smethod_4(string path)
	{
		path = path.TrimEnd(new char[]
		{
			' ',
			'\\',
			':',
			'/'
		});
		try
		{
			return GClass1281.IsSsd(path) ? EDriveType.SSD : EDriveType.HDD;
		}
		catch (IOException ex)
		{
			Debug.LogError(ex.Message);
		}
		return EDriveType.Unknown;
	}

	// Token: 0x06009103 RID: 37123 RVA: 0x004B0578 File Offset: 0x004AE778
	public static EDriveType smethod_5()
	{
		foreach (DriveInfo driveInfo in DriveInfo.GetDrives())
		{
			if (driveInfo.DriveType == DriveType.Fixed && driveInfo.IsReady)
			{
				DirectoryInfo rootDirectory = driveInfo.RootDirectory;
				string path = ((rootDirectory != null) ? rootDirectory.ToString() : null) + "/pagefile.sys";
				if (File.Exists(path))
				{
					return Class1467.smethod_4(Path.GetPathRoot(path));
				}
			}
		}
		return EDriveType.Unknown;
	}
}
