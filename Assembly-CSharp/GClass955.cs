using System;
using UnityEngine;

// Token: 0x02000855 RID: 2133
public class GClass955
{
	// Token: 0x060044FE RID: 17662 RVA: 0x001A5914 File Offset: 0x001A3B14
	public static Texture2D LoadLUT(GClass955.LUTType type)
	{
		switch (type)
		{
		case GClass955.LUTType.TransformInv_DisneyDiffuse:
			return GClass955.smethod_1(GClass955.Double_0);
		case GClass955.LUTType.TransformInv_GGX:
			return GClass955.smethod_1(GClass955.Double_1);
		case GClass955.LUTType.AmpDiffAmpSpecFresnel:
			return GClass955.smethod_2(GClass955.Float_0, GClass955.Float_1, GClass955.Float_2);
		default:
			return null;
		}
	}

	// Token: 0x060044FF RID: 17663 RVA: 0x001A5954 File Offset: 0x001A3B54
	public static Texture2D smethod_0(TextureFormat format, Color[] pixels)
	{
		Texture2D texture2D = new Texture2D(64, 64, format, false, true);
		texture2D.hideFlags = HideFlags.HideAndDontSave;
		texture2D.wrapMode = TextureWrapMode.Clamp;
		texture2D.SetPixels(pixels);
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06004500 RID: 17664 RVA: 0x00380C10 File Offset: 0x0037EE10
	public static Texture2D smethod_1(double[,] LUTTransformInv)
	{
		Color[] array = new Color[4096];
		for (int i = 0; i < 4096; i++)
		{
			array[i] = new Color((float)LUTTransformInv[i, 0], (float)LUTTransformInv[i, 2], (float)LUTTransformInv[i, 4], (float)LUTTransformInv[i, 6]);
		}
		return GClass955.smethod_0(TextureFormat.RGBAHalf, array);
	}

	// Token: 0x06004501 RID: 17665 RVA: 0x00380C70 File Offset: 0x0037EE70
	public static Texture2D smethod_2(float[] LUTScalar0, float[] LUTScalar1, float[] LUTScalar2)
	{
		Color[] array = new Color[4096];
		for (int i = 0; i < 4096; i++)
		{
			array[i] = new Color(LUTScalar0[i], LUTScalar1[i], LUTScalar2[i], 0f);
		}
		return GClass955.smethod_0(TextureFormat.RGBAHalf, array);
	}

	// Token: 0x06004503 RID: 17667 RVA: 0x00380CBC File Offset: 0x0037EEBC
	// Note: this type is marked as 'beforefieldinit'.
	static GClass955()
	{
		/*
An exception occurred when decompiling this method (06004503)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void GClass955::.cctor()

 ---> System.ArgumentException: Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection.
   at System.Collections.Generic.List`1.GetRange(Int32 index, Int32 count)
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 599
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 414
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 479
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 414
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 270
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 254
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 151
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x040038D4 RID: 14548
	[NonSerialized]
	public static double[,] Double_0;

	// Token: 0x040038D5 RID: 14549
	[NonSerialized]
	public static float[] Float_0;

	// Token: 0x040038D6 RID: 14550
	[NonSerialized]
	public static double[,] Double_1;

	// Token: 0x040038D7 RID: 14551
	[NonSerialized]
	public static float[] Float_1;

	// Token: 0x040038D8 RID: 14552
	[NonSerialized]
	public static float[] Float_2;

	// Token: 0x040038D9 RID: 14553
	[NonSerialized]
	public const int Int_0 = 64;

	// Token: 0x040038DA RID: 14554
	[NonSerialized]
	public const int Int_1 = 3;

	// Token: 0x02002533 RID: 9523
	public enum LUTType
	{
		// Token: 0x0400DB6F RID: 56175
		TransformInv_DisneyDiffuse,
		// Token: 0x0400DB70 RID: 56176
		TransformInv_GGX,
		// Token: 0x0400DB71 RID: 56177
		AmpDiffAmpSpecFresnel
	}
}
