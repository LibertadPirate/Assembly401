using System;
using UnityEngine;

// Token: 0x020000D5 RID: 213
public abstract class GClass10
{
	// Token: 0x06000592 RID: 1426 RVA: 0x00179260 File Offset: 0x00177460
	public static void Clear()
	{
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x00179262 File Offset: 0x00177462
	public static void LogToFilter(string inLog, string inFilterName, UnityEngine.Object inContext = null)
	{
		Debug.Log(inLog + "\nCPAPI:{\"cmd\":\"Filter\", \"name\":\"" + inFilterName + "\"}", inContext);
	}

	// Token: 0x06000594 RID: 1428 RVA: 0x0017927B File Offset: 0x0017747B
	public static void LogAsType(string inLog, string inTypeName, UnityEngine.Object inContext = null)
	{
		Debug.Log(inLog + "\nCPAPI:{\"cmd\":\"LogType\", \"name\":\"" + inTypeName + "\"}", inContext);
	}

	// Token: 0x06000595 RID: 1429 RVA: 0x00179294 File Offset: 0x00177494
	public static void Watch(string inName, string inValue)
	{
		Debug.Log(string.Concat(new string[]
		{
			inName,
			" : ",
			inValue,
			"\nCPAPI:{\"cmd\":\"Watch\", \"name\":\"",
			inName,
			"\"}"
		}));
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x001792CA File Offset: 0x001774CA
	public static void Search(string inText)
	{
		Debug.Log("\nCPAPI:{\"cmd\":\"Search\", \"text\":\"" + inText + "\"}");
	}
}
