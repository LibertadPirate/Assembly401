using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Token: 0x0200072E RID: 1838
public abstract class GClass900
{
	// Token: 0x06003CE5 RID: 15589 RVA: 0x00363174 File Offset: 0x00361374
	public static bool Save(string filename, AudioClip clip)
	{
		if (!filename.ToLower().EndsWith(".wav"))
		{
			filename += ".wav";
		}
		string text = Path.Combine(Application.persistentDataPath, filename);
		Debug.Log(text);
		Directory.CreateDirectory(Path.GetDirectoryName(text));
		using (FileStream fileStream = GClass900.smethod_0(text))
		{
			GClass900.smethod_1(fileStream, clip);
			GClass900.smethod_2(fileStream, clip);
		}
		return true;
	}

	// Token: 0x06003CE6 RID: 15590 RVA: 0x003631F0 File Offset: 0x003613F0
	public static AudioClip TrimSilence(AudioClip clip, float min)
	{
		float[] array = new float[clip.samples];
		clip.GetData(array, 0);
		return GClass900.TrimSilence(new List<float>(array), min, clip.channels, clip.frequency);
	}

	// Token: 0x06003CE7 RID: 15591 RVA: 0x0019FE54 File Offset: 0x0019E054
	public static AudioClip TrimSilence(List<float> samples, float min, int channels, int hz)
	{
		return GClass900.TrimSilence(samples, min, channels, hz, false, false);
	}

	// Token: 0x06003CE8 RID: 15592 RVA: 0x0036322C File Offset: 0x0036142C
	public static AudioClip TrimSilence(List<float> samples, float min, int channels, int hz, bool _3D, bool stream)
	{
		int num = 0;
		while (num < samples.Count && Mathf.Abs(samples[num]) <= min)
		{
			num++;
		}
		samples.RemoveRange(0, num);
		num = samples.Count - 1;
		while (num > 0 && Mathf.Abs(samples[num]) <= min)
		{
			num--;
		}
		samples.RemoveRange(num, samples.Count - num);
		AudioClip audioClip = AudioClip.Create("TempClip", samples.Count, channels, hz, _3D, stream);
		audioClip.SetData(samples.ToArray(), 0);
		return audioClip;
	}

	// Token: 0x06003CE9 RID: 15593 RVA: 0x003632B8 File Offset: 0x003614B8
	public static FileStream smethod_0(string filepath)
	{
		FileStream fileStream = new FileStream(filepath, FileMode.Create);
		byte value = 0;
		for (int i = 0; i < 44; i++)
		{
			fileStream.WriteByte(value);
		}
		return fileStream;
	}

	// Token: 0x06003CEA RID: 15594 RVA: 0x003632E4 File Offset: 0x003614E4
	public static void smethod_1(FileStream fileStream, AudioClip clip)
	{
		float[] array = new float[clip.samples];
		clip.GetData(array, 0);
		short[] array2 = new short[array.Length];
		byte[] array3 = new byte[array.Length * 2];
		int num = 32767;
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = (short)(array[i] * (float)num);
			BitConverter.GetBytes(array2[i]).CopyTo(array3, i * 2);
		}
		fileStream.Write(array3, 0, array3.Length);
	}

	// Token: 0x06003CEB RID: 15595 RVA: 0x0036335C File Offset: 0x0036155C
	public static void smethod_2(FileStream fileStream, AudioClip clip)
	{
		int frequency = clip.frequency;
		int channels = clip.channels;
		int samples = clip.samples;
		fileStream.Seek(0L, SeekOrigin.Begin);
		byte[] bytes = Encoding.UTF8.GetBytes("RIFF");
		fileStream.Write(bytes, 0, 4);
		byte[] bytes2 = BitConverter.GetBytes(fileStream.Length - 8L);
		fileStream.Write(bytes2, 0, 4);
		byte[] bytes3 = Encoding.UTF8.GetBytes("WAVE");
		fileStream.Write(bytes3, 0, 4);
		byte[] bytes4 = Encoding.UTF8.GetBytes("fmt ");
		fileStream.Write(bytes4, 0, 4);
		byte[] bytes5 = BitConverter.GetBytes(16);
		fileStream.Write(bytes5, 0, 4);
		byte[] bytes6 = BitConverter.GetBytes(1);
		fileStream.Write(bytes6, 0, 2);
		byte[] bytes7 = BitConverter.GetBytes(channels);
		fileStream.Write(bytes7, 0, 2);
		byte[] bytes8 = BitConverter.GetBytes(frequency);
		fileStream.Write(bytes8, 0, 4);
		byte[] bytes9 = BitConverter.GetBytes(frequency * channels * 2);
		fileStream.Write(bytes9, 0, 4);
		ushort value = (ushort)(channels * 2);
		fileStream.Write(BitConverter.GetBytes(value), 0, 2);
		byte[] bytes10 = BitConverter.GetBytes(16);
		fileStream.Write(bytes10, 0, 2);
		byte[] bytes11 = Encoding.UTF8.GetBytes("data");
		fileStream.Write(bytes11, 0, 4);
		byte[] bytes12 = BitConverter.GetBytes(samples * channels * 2);
		fileStream.Write(bytes12, 0, 4);
	}

	// Token: 0x04003203 RID: 12803
	[NonSerialized]
	public const int Int_0 = 44;
}
