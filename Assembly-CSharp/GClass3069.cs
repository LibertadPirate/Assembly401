using System;

// Token: 0x0200187C RID: 6268
public class GClass3069
{
	// Token: 0x0600C44F RID: 50255 RVA: 0x001F9876 File Offset: 0x001F7A76
	public static void Write<[Attribute1] T>(byte[] buffer, T value, int position) where T : struct, ValueType
	{
		GClass3069.Write<T>(buffer, value, ref position);
	}

	// Token: 0x0600C450 RID: 50256 RVA: 0x005493E8 File Offset: 0x005475E8
	public unsafe static void Write<[Attribute1] T>(byte[] buffer, T value, ref int position) where T : struct, ValueType
	{
		int num = sizeof(T);
		fixed (byte* ptr = &buffer[position])
		{
			*(T*)ptr = value;
		}
		position += num;
	}

	// Token: 0x0600C451 RID: 50257 RVA: 0x001F9881 File Offset: 0x001F7A81
	public static T Read<[Attribute1] T>(byte[] buffer, int position) where T : struct, ValueType
	{
		return GClass3069.Read<T>(buffer, ref position);
	}

	// Token: 0x0600C452 RID: 50258 RVA: 0x00549418 File Offset: 0x00547618
	public unsafe static T Read<[Attribute1] T>(byte[] buffer, ref int position) where T : struct, ValueType
	{
		int num = sizeof(T);
		T result;
		fixed (byte* ptr = &buffer[position])
		{
			result = *(T*)ptr;
		}
		position += num;
		return result;
	}

	// Token: 0x0600C453 RID: 50259 RVA: 0x001F988B File Offset: 0x001F7A8B
	public static void EnsureCapacity(ref byte[] buffer, int bufferCount)
	{
		if (buffer.Length >= bufferCount)
		{
			return;
		}
		Array.Resize<byte>(ref buffer, (bufferCount - 1 >> 8) + 1 << 8);
	}
}
