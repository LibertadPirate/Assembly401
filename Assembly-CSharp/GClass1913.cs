using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001039 RID: 4153
public abstract class GClass1913
{
	// Token: 0x0600804E RID: 32846 RVA: 0x00478164 File Offset: 0x00476364
	public static void SafeOnItemAddedInvoke(this IOnItemAdded handler, GEventArgs2 obj)
	{
		try
		{
			handler.OnItemAdded(obj);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<IOnItemAdded>(handler, e, "SafeOnItemAddedInvoke");
		}
	}

	// Token: 0x0600804F RID: 32847 RVA: 0x0047819C File Offset: 0x0047639C
	public static void SafeOnItemRemovedInvoke(this IOnItemRemoved handler, GEventArgs3 obj)
	{
		try
		{
			handler.OnItemRemoved(obj);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<IOnItemRemoved>(handler, e, "SafeOnItemRemovedInvoke");
		}
	}

	// Token: 0x06008050 RID: 32848 RVA: 0x004781D4 File Offset: 0x004763D4
	public static void SafeOnMagazineChangeInvoke(this GInterface182 handler, MagazineItemClass magazine)
	{
		try
		{
			handler.OnMagazineChange(magazine);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface182>(handler, e, "SafeOnMagazineChangeInvoke");
		}
	}

	// Token: 0x06008051 RID: 32849 RVA: 0x0047820C File Offset: 0x0047640C
	public static void SafeOnLoadMagazineInvoke(this GInterface183 handler, GEventArgs7 args)
	{
		try
		{
			handler.OnLoadMagazine(args);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface183>(handler, e, "SafeOnLoadMagazineInvoke");
		}
	}

	// Token: 0x06008052 RID: 32850 RVA: 0x00478244 File Offset: 0x00476444
	public static void SafeOnUnloadMagazineInvoke(this GInterface184 handler, GEventArgs8 args)
	{
		try
		{
			handler.OnUnloadMagazine(args);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface184>(handler, e, "SafeOnUnloadMagazineInvoke");
		}
	}

	// Token: 0x06008053 RID: 32851 RVA: 0x0047827C File Offset: 0x0047647C
	public static void SafeOnInventoryMagazineCheckInvoke(this GInterface185 handler, MagazineItemClass item, float time, bool status)
	{
		try
		{
			handler.OnInventoryMagazineCheck(item, time, status);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface185>(handler, e, "SafeOnInventoryMagazineCheckInvoke");
		}
	}

	// Token: 0x06008054 RID: 32852 RVA: 0x004782B4 File Offset: 0x004764B4
	public static void SafeOnRefreshItemInvoke(this GInterface186 handler, GEventArgs18 args)
	{
		try
		{
			handler.OnRefreshItem(args);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface186>(handler, e, "SafeOnRefreshItemInvoke");
		}
	}

	// Token: 0x06008055 RID: 32853 RVA: 0x004782EC File Offset: 0x004764EC
	public static void SafeOnDrainInvoke(this GInterface187 handler, GEventArgs13 args)
	{
		try
		{
			handler.OnDrain(args);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface187>(handler, e, "SafeOnDrainInvoke");
		}
	}

	// Token: 0x06008056 RID: 32854 RVA: 0x00478324 File Offset: 0x00476524
	public static void SafeOnBindItemInvoke(this GInterface188 handler, GEventArgs11 args)
	{
		try
		{
			handler.OnBindItem(args);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface188>(handler, e, "SafeOnBindItemInvoke");
		}
	}

	// Token: 0x06008057 RID: 32855 RVA: 0x0047835C File Offset: 0x0047655C
	public static void SafeOnUnbindItemInvoke(this GInterface189 handler, GEventArgs12 args)
	{
		try
		{
			handler.OnUnbindItem(args);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface189>(handler, e, "SafeOnUnbindItemInvoke");
		}
	}

	// Token: 0x06008058 RID: 32856 RVA: 0x00478394 File Offset: 0x00476594
	public static void SafeOnSetInHandsInvoke(this IOnSetInHands handler, GEventArgs9 args)
	{
		try
		{
			handler.OnSetInHands(args);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<IOnSetInHands>(handler, e, "SafeOnSetInHandsInvoke");
		}
	}

	// Token: 0x06008059 RID: 32857 RVA: 0x004783CC File Offset: 0x004765CC
	public static void SafeOnRemoveFromHandsInvoke(this GInterface191 handler, GEventArgs10 args)
	{
		try
		{
			handler.OnRemoveFromHands(args);
		}
		catch (Exception e)
		{
			GClass1913.smethod_0<GInterface191>(handler, e, "SafeOnRemoveFromHandsInvoke");
		}
	}

	// Token: 0x0600805A RID: 32858 RVA: 0x001CD5F0 File Offset: 0x001CB7F0
	public static void smethod_0<T>(T handler, Exception e, [CallerMemberName] string methodName = "UNKNOWN")
	{
		Debug.LogErrorFormat("{0}: {1}, can't process {2}:{3}", new object[]
		{
			typeof(T).Name,
			handler,
			methodName,
			e
		});
	}
}
