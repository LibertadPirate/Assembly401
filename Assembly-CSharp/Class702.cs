using System;
using System.Collections;

// Token: 0x02000964 RID: 2404
public abstract class Class702
{
	// Token: 0x06004E4A RID: 20042 RVA: 0x003B8A20 File Offset: 0x003B6C20
	public static bool ContainsKeyword(this Array array, string kwrd)
	{
		using (IEnumerator enumerator = array.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if ((string)enumerator.Current == kwrd)
				{
					return true;
				}
			}
		}
		return false;
	}
}
