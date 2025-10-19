using System;

// Token: 0x020011C0 RID: 4544
public abstract class GClass2243
{
	// Token: 0x06008EF0 RID: 36592 RVA: 0x001D7B7A File Offset: 0x001D5D7A
	public static T? GetNested<T>(this T t) where T : struct, GInterface217<T>
	{
		return (T?)t.Nested;
	}

	// Token: 0x06008EF1 RID: 36593 RVA: 0x004A6718 File Offset: 0x004A4918
	public static void AttachTo<T>(this T nested, ref T? t) where T : struct, GInterface217<T>
	{
		if (t == null)
		{
			t = new T?(nested);
			return;
		}
		T valueOrDefault = t.GetValueOrDefault();
		t = new T?(valueOrDefault.smethod_0(ref nested));
	}

	// Token: 0x06008EF2 RID: 36594 RVA: 0x001D7B8E File Offset: 0x001D5D8E
	public static T smethod_0<T>(this T t, ref T nested) where T : GInterface217<T>
	{
		if (t.Nested == null)
		{
			t.Nested = nested;
		}
		else
		{
			t.Nested.smethod_1(ref nested);
		}
		return t;
	}

	// Token: 0x06008EF3 RID: 36595 RVA: 0x001D7BCD File Offset: 0x001D5DCD
	public static void smethod_1<T>(this GInterface217<T> t, ref T nested) where T : GInterface217<T>
	{
		while (t.Nested != null)
		{
			t = t.Nested;
		}
		t.Nested = nested;
	}

	// Token: 0x06008EF4 RID: 36596 RVA: 0x004A6754 File Offset: 0x004A4954
	public static void AttachToOrUpdate<T>(this T child, ref T? root) where T : struct, GInterface216<T>
	{
		if (root == null)
		{
			root = new T?(child);
			return;
		}
		T valueOrDefault = root.GetValueOrDefault();
		root = new T?(ref valueOrDefault.smethod_2(ref child));
	}

	// Token: 0x06008EF5 RID: 36597 RVA: 0x004A6798 File Offset: 0x004A4998
	public static T smethod_2<T>(this T root, ref T child) where T : struct, GInterface216<T>
	{
		if (root.TryUpdate(child))
		{
			return root;
		}
		if (root.Nested == null)
		{
			return root.smethod_0(ref child);
		}
		T valueOrDefault = root.GetNested<T>().GetValueOrDefault();
		root.Nested = ref valueOrDefault.smethod_2(ref child);
		return root;
	}
}
