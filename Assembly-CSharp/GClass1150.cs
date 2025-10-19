using System;
using UnityEngine;

// Token: 0x02000AB3 RID: 2739
public class GClass1150
{
	// Token: 0x06005893 RID: 22675 RVA: 0x001B3409 File Offset: 0x001B1609
	public virtual void LogError(EAudioPortalError error, string portalName)
	{
		if (error != EAudioPortalError.CanNotSetPortal)
		{
			if (error == EAudioPortalError.MultipleConnections)
			{
				Debug.LogWarning("Spatial Audio Portal '" + portalName + "' already has been assigned with a pair of rooms that it connects. Each portal can only connect one room pair.");
				return;
			}
		}
		else
		{
			Debug.LogWarning("Cannot set portal '" + portalName + "' as 'closed', since it is a wall.");
		}
	}
}
