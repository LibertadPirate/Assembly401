using System;
using System.Collections.Generic;
using System.Text;

// Token: 0x020003E2 RID: 994
public class GClass546
{
	// Token: 0x06002079 RID: 8313 RVA: 0x0018C76E File Offset: 0x0018A96E
	public void AddLog(string log)
	{
		this._collectedErrors.Add(log);
	}

	// Token: 0x0600207A RID: 8314 RVA: 0x002F7588 File Offset: 0x002F5788
	public void ClearAndPrint()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string str in this._collectedErrors)
		{
			stringBuilder.Append("\n" + str);
		}
		this._collectedErrors.Clear();
	}

	// Token: 0x04001738 RID: 5944
	public List<string> _collectedErrors = new List<string>();
}
