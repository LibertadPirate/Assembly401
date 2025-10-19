using System;
using System.IO;
using System.Text;
using ComponentAce.Compression.Libs.zlib;

// Token: 0x02000D8F RID: 3471
public class GClass1456
{
	// Token: 0x06006AA4 RID: 27300 RVA: 0x0042E56C File Offset: 0x0042C76C
	public static void CompressData(byte[] inData, out byte[] outData)
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (ZOutputStream zoutputStream = new ZOutputStream(memoryStream, -1))
			{
				using (Stream stream = new MemoryStream(inData))
				{
					GClass1456.CopyStream(stream, zoutputStream);
					zoutputStream.finish();
					outData = memoryStream.ToArray();
				}
			}
		}
	}

	// Token: 0x06006AA5 RID: 27301 RVA: 0x0042E5EC File Offset: 0x0042C7EC
	public static void DecompressData(byte[] inData, out byte[] outData)
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (ZOutputStream zoutputStream = new ZOutputStream(memoryStream))
			{
				using (Stream stream = new MemoryStream(inData))
				{
					GClass1456.CopyStream(stream, zoutputStream);
					zoutputStream.finish();
					outData = memoryStream.ToArray();
				}
			}
		}
	}

	// Token: 0x06006AA6 RID: 27302 RVA: 0x0042E66C File Offset: 0x0042C86C
	public static void CopyStream(Stream input, Stream output)
	{
		byte[] buffer = new byte[2000];
		int count;
		while ((count = input.Read(buffer, 0, 2000)) > 0)
		{
			output.Write(buffer, 0, count);
		}
		output.Flush();
	}

	// Token: 0x06006AA7 RID: 27303 RVA: 0x0042E6A8 File Offset: 0x0042C8A8
	public static string UnZipString(byte[] inData)
	{
		byte[] bytes;
		GClass1456.DecompressData(inData, out bytes);
		return Encoding.UTF8.GetString(bytes);
	}
}
