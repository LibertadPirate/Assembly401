using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000966 RID: 2406
public class GClass1001
{
	// Token: 0x06004E92 RID: 20114 RVA: 0x003BEEB8 File Offset: 0x003BD0B8
	public void method_0(Camera camera, CommandBuffer cmdBuf)
	{
		SSAA component = camera.GetComponent<SSAA>();
		this.Cameras.Add(camera, cmdBuf);
		this.SSAAs.Add(camera, component);
	}

	// Token: 0x06004E93 RID: 20115 RVA: 0x001AC4D5 File Offset: 0x001AA6D5
	public GClass1001(string bufferName, CameraEvent cameraEvent)
	{
		this.BufferName = bufferName;
		this.CameraEvent = cameraEvent;
	}

	// Token: 0x06004E94 RID: 20116 RVA: 0x003BEEE8 File Offset: 0x003BD0E8
	public CommandBuffer OnRenderObject()
	{
		Camera current = Camera.current;
		if (!current)
		{
			return null;
		}
		CommandBuffer commandBuffer;
		if (!this.Cameras.TryGetValue(current, out commandBuffer))
		{
			commandBuffer = GClass1001.FindOrCreate(current, this.CameraEvent, this.BufferName);
			this.method_0(current, commandBuffer);
		}
		return commandBuffer;
	}

	// Token: 0x06004E95 RID: 20117 RVA: 0x001AC501 File Offset: 0x001AA701
	public CommandBuffer GetForCamera(Camera camera)
	{
		return GClass1001.FindOrCreate(camera, this.CameraEvent, this.BufferName);
	}

	// Token: 0x06004E96 RID: 20118 RVA: 0x003BEF34 File Offset: 0x003BD134
	public bool OnRenderObject(out CommandBuffer buffer)
	{
		buffer = null;
		Camera current = Camera.current;
		if (!current)
		{
			return false;
		}
		if (this.Cameras.TryGetValue(current, out buffer))
		{
			return false;
		}
		buffer = GClass1001.FindOrCreate(current, this.CameraEvent, this.BufferName);
		this.method_0(current, buffer);
		return true;
	}

	// Token: 0x06004E97 RID: 20119 RVA: 0x003BEF84 File Offset: 0x003BD184
	public bool UpdateOnRenderObject(out CommandBuffer buffer)
	{
		buffer = null;
		Camera current = Camera.current;
		if (!current)
		{
			return false;
		}
		if (this.Cameras.TryGetValue(current, out buffer))
		{
			this.Cameras.Remove(current);
			this.SSAAs.Remove(current);
		}
		buffer = GClass1001.FindOrCreate(current, this.CameraEvent, this.BufferName);
		this.method_0(current, buffer);
		return true;
	}

	// Token: 0x06004E98 RID: 20120 RVA: 0x003BEFEC File Offset: 0x003BD1EC
	public bool UpdateOnPreCullRender(out CommandBuffer buffer)
	{
		buffer = null;
		Camera current = Camera.current;
		if (!current)
		{
			return false;
		}
		if (this.Cameras.TryGetValue(current, out buffer))
		{
			return true;
		}
		buffer = GClass1001.FindOrCreate(current, this.CameraEvent, this.BufferName);
		this.method_0(current, buffer);
		return true;
	}

	// Token: 0x06004E99 RID: 20121 RVA: 0x003BF03C File Offset: 0x003BD23C
	public SSAA GetSSAAComponent()
	{
		Camera current = Camera.current;
		if (!current)
		{
			return null;
		}
		SSAA result = null;
		if (this.SSAAs.TryGetValue(current, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06004E9A RID: 20122 RVA: 0x003BF070 File Offset: 0x003BD270
	public static CommandBuffer smethod_0(Camera camera, CameraEvent cameraEvent, string name)
	{
		CommandBuffer[] commandBuffers = camera.GetCommandBuffers(cameraEvent);
		for (int i = 0; i < commandBuffers.Length; i++)
		{
			if (commandBuffers[i].name == name)
			{
				return commandBuffers[i];
			}
		}
		return null;
	}

	// Token: 0x06004E9B RID: 20123 RVA: 0x003BF0A8 File Offset: 0x003BD2A8
	public static CommandBuffer FindOrCreate(Camera camera, CameraEvent cameraEvent, string name)
	{
		CommandBuffer commandBuffer = GClass1001.smethod_0(camera, cameraEvent, name);
		if (commandBuffer == null)
		{
			commandBuffer = new CommandBuffer
			{
				name = name
			};
			camera.AddCommandBuffer(cameraEvent, commandBuffer);
		}
		return commandBuffer;
	}

	// Token: 0x06004E9C RID: 20124 RVA: 0x003BF0D8 File Offset: 0x003BD2D8
	public void DestroyBuffers()
	{
		foreach (KeyValuePair<Camera, CommandBuffer> keyValuePair in this.Cameras)
		{
			if (keyValuePair.Key)
			{
				keyValuePair.Key.RemoveCommandBuffer(this.CameraEvent, keyValuePair.Value);
			}
		}
		this.Cameras.Clear();
		this.SSAAs.Clear();
	}

	// Token: 0x040045CE RID: 17870
	public readonly Dictionary<Camera, CommandBuffer> Cameras = new Dictionary<Camera, CommandBuffer>();

	// Token: 0x040045CF RID: 17871
	public readonly Dictionary<Camera, SSAA> SSAAs = new Dictionary<Camera, SSAA>();

	// Token: 0x040045D0 RID: 17872
	public readonly string BufferName;

	// Token: 0x040045D1 RID: 17873
	public readonly CameraEvent CameraEvent;
}
