using System;
using GPUInstancer;
using UnityEngine;

// Token: 0x02000C49 RID: 3145
public abstract class GClass1262
{
	// Token: 0x0600617E RID: 24958 RVA: 0x00406B48 File Offset: 0x00404D48
	public static void SetupComputeSetDataPartial()
	{
		if (GClass1262.computeBufferSetDataPartial == null)
		{
			GClass1262.computeBufferSetDataPartial = Resources.Load<ComputeShader>(GClass1262.COMPUTE_SET_DATA_PARTIAL_RESOURCE_PATH);
			if (GClass1262.computeBufferSetDataPartial != null)
			{
				GClass1262.computeBufferSetDataPartialKernelId = GClass1262.computeBufferSetDataPartial.FindKernel(GClass1262.COMPUTE_SET_DATA_PARTIAL_KERNEL);
				GClass1262.computeBufferSetDataSingleKernelId = GClass1262.computeBufferSetDataPartial.FindKernel(GClass1262.COMPUTE_SET_DATA_SINGLE_KERNEL);
			}
		}
	}

	// Token: 0x0600617F RID: 24959 RVA: 0x001B9199 File Offset: 0x001B7399
	public static void SetupComputeTextureUtils()
	{
		if (GClass1262.computeTextureUtils == null)
		{
			GClass1262.computeTextureUtils = Resources.Load<ComputeShader>(GClass1262.COMPUTE_TEXTURE_UTILS_PATH);
			if (GClass1262.computeTextureUtils != null)
			{
				GClass1262.computeTextureUtilsCopyTextureId = GClass1262.computeTextureUtils.FindKernel(GClass1262.COMPUTE_COPY_TEXTURE_KERNEL);
			}
		}
	}

	// Token: 0x06006180 RID: 24960 RVA: 0x00406BA8 File Offset: 0x00404DA8
	public static void SetupComputeRuntimeModification()
	{
		if (GClass1262.computeRuntimeModification == null)
		{
			GClass1262.computeRuntimeModification = Resources.Load<ComputeShader>(GClass1262.COMPUTE_RUNTIME_MODIFICATION_RESOURCE_PATH);
			if (GClass1262.computeRuntimeModification != null)
			{
				GClass1262.computeBufferTransformOffsetId = GClass1262.computeRuntimeModification.FindKernel(GClass1262.COMPUTE_TRANSFORM_OFFSET_KERNEL);
				GClass1262.computeRemoveInsideBoundsId = GClass1262.computeRuntimeModification.FindKernel(GClass1262.COMPUTE_REMOVE_INSIDE_BOUNDS_KERNEL);
				GClass1262.computeRemoveInsideBoxId = GClass1262.computeRuntimeModification.FindKernel(GClass1262.COMPUTE_REMOVE_INSIDE_BOX_KERNEL);
				GClass1262.computeRemoveInsideSphereId = GClass1262.computeRuntimeModification.FindKernel(GClass1262.COMPUTE_REMOVE_INSIDE_SPHERE_KERNEL);
				GClass1262.computeRemoveInsideCapsuleId = GClass1262.computeRuntimeModification.FindKernel(GClass1262.COMPUTE_REMOVE_INSIDE_CAPSULE_KERNEL);
			}
		}
	}

	// Token: 0x06006181 RID: 24961 RVA: 0x001B91D8 File Offset: 0x001B73D8
	public static string GetDefaultPath()
	{
		if (string.IsNullOrEmpty(GClass1262.String_0) && string.IsNullOrEmpty(GClass1262.String_0))
		{
			GClass1262.String_0 = "Assets/GPUInstancer/";
		}
		return GClass1262.String_0;
	}

	// Token: 0x04005636 RID: 22070
	public static GPUInstancerSettings gpuiSettings;

	// Token: 0x04005637 RID: 22071
	public static readonly Matrix4x4 zeroMatrix = Matrix4x4.zero;

	// Token: 0x04005638 RID: 22072
	public static readonly int STRIDE_SIZE_MATRIX4X4 = 64;

	// Token: 0x04005639 RID: 22073
	public static readonly int STRIDE_SIZE_BOOL = 4;

	// Token: 0x0400563A RID: 22074
	public static readonly int STRIDE_SIZE_INT = 4;

	// Token: 0x0400563B RID: 22075
	public static readonly int STRIDE_SIZE_FLOAT = 4;

	// Token: 0x0400563C RID: 22076
	public static readonly int STRIDE_SIZE_FLOAT4 = 16;

	// Token: 0x0400563D RID: 22077
	public const float FADE_DIST = 5f;

	// Token: 0x0400563E RID: 22078
	public static float COMPUTE_SHADER_THREAD_COUNT = 512f;

	// Token: 0x0400563F RID: 22079
	public static float COMPUTE_SHADER_THREAD_COUNT_2D = 16f;

	// Token: 0x04005640 RID: 22080
	public static int COMPUTE_MAX_LOD_BUFFER = 4;

	// Token: 0x04005641 RID: 22081
	public static int TEXTURE_MAX_SIZE = 16384;

	// Token: 0x04005642 RID: 22082
	public static bool DETAIL_STORE_INSTANCE_DATA = false;

	// Token: 0x04005643 RID: 22083
	public static readonly string GUID_COMPUTE_PLATFORM_DEFINES = "74a30c752a8958c45a96bc127e05f114";

	// Token: 0x04005644 RID: 22084
	public static readonly string GUID_CGINC_PLATFORM_DEPENDENT = "79e50e99a1888054cb229e1c710f1795";

	// Token: 0x04005645 RID: 22085
	public static readonly string[] CAMERA_COMPUTE_KERNELS = new string[]
	{
		"CSInstancedCameraCalculationKernel",
		"CSInstancedCameraCalculationKernelCrossFade"
	};

	// Token: 0x04005646 RID: 22086
	public static readonly string[] VISIBILITY_COMPUTE_KERNELS = new string[]
	{
		"CSInstancedRenderingVisibilityKernelLOD0",
		"CSInstancedRenderingVisibilityKernelLOD1",
		"CSInstancedRenderingVisibilityKernelLOD2",
		"CSInstancedRenderingVisibilityKernelLOD3"
	};

	// Token: 0x04005647 RID: 22087
	public static readonly string CAMERA_COMPUTE_RESOURCE_PATH = "Compute/CSInstancedCameraCalculationKernel";

	// Token: 0x04005648 RID: 22088
	public static readonly string CAMERA_VR_COMPUTE_RESOURCE_PATH = "Compute/CSInstancedCameraCalculationKernelVR";

	// Token: 0x04005649 RID: 22089
	public static readonly string VISIBILITY_COMPUTE_RESOURCE_PATH = "Compute/CSInstancedRenderingVisibilityKernel";

	// Token: 0x0400564A RID: 22090
	public static readonly string VISIBILITY_COMPUTE_RESOURCE_PATH_VULKAN = "Compute/CSInstancedRenderingVisibilityKernelVulkan";

	// Token: 0x0400564B RID: 22091
	public static readonly string BUFFER_TO_TEXTURE_COMPUTE_RESOURCE_PATH = "Compute/CSInstancedBufferToTexture";

	// Token: 0x0400564C RID: 22092
	public static readonly string BUFFER_TO_TEXTURE_KERNEL = "CSInstancedBufferToTextureKernel";

	// Token: 0x0400564D RID: 22093
	public static readonly int BUFFER_COROUTINE_STEP_NUMBER = 16384;

	// Token: 0x0400564E RID: 22094
	public static int DETAIL_BUFFER_MERGE_FRAME_LIMIT = 1024;

	// Token: 0x0400564F RID: 22095
	public static readonly string COMPUTE_SET_DATA_PARTIAL_RESOURCE_PATH = "Compute/CSInstancedComputeBufferSetDataPartialKernel";

	// Token: 0x04005650 RID: 22096
	public static readonly string COMPUTE_SET_DATA_PARTIAL_KERNEL = "CSInstancedComputeBufferSetDataPartialKernel";

	// Token: 0x04005651 RID: 22097
	public static readonly string COMPUTE_SET_DATA_SINGLE_KERNEL = "CSInstancedComputeBufferSetDataSingleKernel";

	// Token: 0x04005652 RID: 22098
	public static ComputeShader computeBufferSetDataPartial;

	// Token: 0x04005653 RID: 22099
	public static int computeBufferSetDataPartialKernelId;

	// Token: 0x04005654 RID: 22100
	public static int computeBufferSetDataSingleKernelId;

	// Token: 0x04005655 RID: 22101
	public static readonly string COMPUTE_BILLBOARD_RESOURCE_PATH = "Compute/CSBillboard";

	// Token: 0x04005656 RID: 22102
	public static readonly string COMPUTE_BILLBOARD_DILATION_KERNEL = "CSBillboardDilate";

	// Token: 0x04005657 RID: 22103
	public static readonly string COMPUTE_TEXTURE_UTILS_PATH = "Compute/CSTextureUtils";

	// Token: 0x04005658 RID: 22104
	public static readonly string COMPUTE_COPY_TEXTURE_KERNEL = "CSCopyTexture";

	// Token: 0x04005659 RID: 22105
	public static ComputeShader computeTextureUtils;

	// Token: 0x0400565A RID: 22106
	public static int computeTextureUtilsCopyTextureId;

	// Token: 0x0400565B RID: 22107
	public static readonly string GRASS_INSTANTIATION_KERNEL = "CSInstancedRenderingGrassInstantiationKernel";

	// Token: 0x0400565C RID: 22108
	public static readonly string GRASS_INSTANTIATION_RESOURCE_PATH = "Compute/CSInstancedRenderingGrassInstantiationKernel";

	// Token: 0x0400565D RID: 22109
	public static readonly string TREE_INSTANTIATION_KERNEL = "CSTreeInstantiationKernel";

	// Token: 0x0400565E RID: 22110
	public static readonly string TREE_INSTANTIATION_RESOURCE_PATH = "Compute/CSTreeInstantiationKernel";

	// Token: 0x0400565F RID: 22111
	public static readonly string COMPUTE_RUNTIME_MODIFICATION_RESOURCE_PATH = "Compute/CSRuntimeModification";

	// Token: 0x04005660 RID: 22112
	public static readonly string COMPUTE_TRANSFORM_OFFSET_KERNEL = "CSInstancedTransformOffsetKernel";

	// Token: 0x04005661 RID: 22113
	public static readonly string COMPUTE_REMOVE_INSIDE_BOUNDS_KERNEL = "CSRemoveInsideBounds";

	// Token: 0x04005662 RID: 22114
	public static readonly string COMPUTE_REMOVE_INSIDE_BOX_KERNEL = "CSRemoveInsideBox";

	// Token: 0x04005663 RID: 22115
	public static readonly string COMPUTE_REMOVE_INSIDE_SPHERE_KERNEL = "CSRemoveInsideSphere";

	// Token: 0x04005664 RID: 22116
	public static readonly string COMPUTE_REMOVE_INSIDE_CAPSULE_KERNEL = "CSRemoveInsideCapsule";

	// Token: 0x04005665 RID: 22117
	public static ComputeShader computeRuntimeModification;

	// Token: 0x04005666 RID: 22118
	public static int computeBufferTransformOffsetId;

	// Token: 0x04005667 RID: 22119
	public static int computeRemoveInsideBoundsId;

	// Token: 0x04005668 RID: 22120
	public static int computeRemoveInsideBoxId;

	// Token: 0x04005669 RID: 22121
	public static int computeRemoveInsideSphereId;

	// Token: 0x0400566A RID: 22122
	public static int computeRemoveInsideCapsuleId;

	// Token: 0x0400566B RID: 22123
	public static readonly string SHADER_UNITY_STANDARD = "Standard";

	// Token: 0x0400566C RID: 22124
	public static readonly string SHADER_UNITY_STANDARD_SPECULAR = "Standard (Specular setup)";

	// Token: 0x0400566D RID: 22125
	public static readonly string SHADER_UNITY_STANDARD_ROUGHNESS = "Standard (Roughness setup)";

	// Token: 0x0400566E RID: 22126
	public static readonly string SHADER_UNITY_VERTEXLIT = "VertexLit";

	// Token: 0x0400566F RID: 22127
	public static readonly string SHADER_UNITY_SPEED_TREE = "Nature/SpeedTree";

	// Token: 0x04005670 RID: 22128
	public static readonly string SHADER_UNITY_SPEED_TREE_8 = "Nature/SpeedTree8";

	// Token: 0x04005671 RID: 22129
	public static readonly string SHADER_UNITY_TREE_CREATOR_BARK = "Nature/Tree Creator Bark";

	// Token: 0x04005672 RID: 22130
	public static readonly string SHADER_UNITY_TREE_CREATOR_BARK_OPTIMIZED = "Hidden/Nature/Tree Creator Bark Optimized";

	// Token: 0x04005673 RID: 22131
	public static readonly string SHADER_UNITY_TREE_CREATOR_LEAVES = "Nature/Tree Creator Leaves";

	// Token: 0x04005674 RID: 22132
	public static readonly string SHADER_UNITY_TREE_CREATOR_LEAVES_OPTIMIZED = "Hidden/Nature/Tree Creator Leaves Optimized";

	// Token: 0x04005675 RID: 22133
	public static readonly string SHADER_UNITY_TREE_CREATOR_LEAVES_FAST = "Nature/Tree Creator Leaves Fast";

	// Token: 0x04005676 RID: 22134
	public static readonly string SHADER_UNITY_TREE_CREATOR_LEAVES_FAST_OPTIMIZED = "Hidden/Nature/Tree Creator Leaves Fast Optimized";

	// Token: 0x04005677 RID: 22135
	public static readonly string SHADER_UNITY_TREE_SOFT_OCCLUSION_BARK = "Nature/Tree Soft Occlusion Bark";

	// Token: 0x04005678 RID: 22136
	public static readonly string SHADER_UNITY_TREE_SOFT_OCCLUSION_LEAVES = "Nature/Tree Soft Occlusion Leaves";

	// Token: 0x04005679 RID: 22137
	public static readonly string SHADER_UNITY_INTERNAL_ERROR = "Hidden/InternalErrorShader";

	// Token: 0x0400567A RID: 22138
	public static readonly string SHADER_GPUI_STANDARD = "GPUInstancer/Standard";

	// Token: 0x0400567B RID: 22139
	public static readonly string SHADER_GPUI_STANDARD_SPECULAR = "GPUInstancer/Standard (Specular setup)";

	// Token: 0x0400567C RID: 22140
	public static readonly string SHADER_GPUI_STANDARD_ROUGHNESS = "GPUInstancer/Standard (Roughness setup)";

	// Token: 0x0400567D RID: 22141
	public static readonly string SHADER_GPUI_VERTEXLIT = "GPUInstancer/VertexLit";

	// Token: 0x0400567E RID: 22142
	public static readonly string SHADER_GPUI_FOLIAGE = "GPUInstancer/Foliage";

	// Token: 0x0400567F RID: 22143
	public static readonly string SHADER_GPUI_FOLIAGE_LWRP = "GPUInstancer/FoliageLWRP";

	// Token: 0x04005680 RID: 22144
	public static readonly string SHADER_GPUI_SHADOWS_ONLY = "Hidden/GPUInstancer/ShadowsOnly";

	// Token: 0x04005681 RID: 22145
	public static readonly string SHADER_GPUI_HIZ_OCCLUSION_GENERATOR = "Hidden/GPUInstancer/HiZOcclusionGenerator";

	// Token: 0x04005682 RID: 22146
	public static readonly string SHADER_GPUI_HIZ_OCCLUSION_DEBUGGER = "Hidden/GPUInstancer/HiZOcclusionDebugger";

	// Token: 0x04005683 RID: 22147
	public static readonly string SHADER_GPUI_SPEED_TREE = "GPUInstancer/Nature/SPDTree";

	// Token: 0x04005684 RID: 22148
	public static readonly string SHADER_GPUI_SPEED_TREE_8 = "GPUInstancer/Nature/SPDTree8";

	// Token: 0x04005685 RID: 22149
	public static readonly string SHADER_GPUI_TREE_PROXY = "Hidden/GPUInstancer/Nature/TreeProxy";

	// Token: 0x04005686 RID: 22150
	public static readonly string SHADER_GPUI_TREE_CREATOR_BARK = "GPUInstancer/Nature/Tree Creator Bark";

	// Token: 0x04005687 RID: 22151
	public static readonly string SHADER_GPUI_TREE_CREATOR_BARK_OPTIMIZED = "GPUInstancer/Nature/Tree Creator Bark Optimized";

	// Token: 0x04005688 RID: 22152
	public static readonly string SHADER_GPUI_TREE_CREATOR_LEAVES = "GPUInstancer/Nature/Tree Creator Leaves";

	// Token: 0x04005689 RID: 22153
	public static readonly string SHADER_GPUI_TREE_CREATOR_LEAVES_OPTIMIZED = "GPUInstancer/Nature/Tree Creator Leaves Optimized";

	// Token: 0x0400568A RID: 22154
	public static readonly string SHADER_GPUI_TREE_CREATOR_LEAVES_FAST = "GPUInstancer/Nature/Tree Creator Leaves Fast";

	// Token: 0x0400568B RID: 22155
	public static readonly string SHADER_GPUI_TREE_CREATOR_LEAVES_FAST_OPTIMIZED = "GPUInstancer/Nature/Tree Creator Leaves Fast Optimized";

	// Token: 0x0400568C RID: 22156
	public static readonly string SHADER_GPUI_TREE_SOFT_OCCLUSION_BARK = "GPUInstancer/Nature/Tree Soft Occlusion Bark";

	// Token: 0x0400568D RID: 22157
	public static readonly string SHADER_GPUI_TREE_SOFT_OCCLUSION_LEAVES = "GPUInstancer/Nature/Tree Soft Occlusion Leaves";

	// Token: 0x0400568E RID: 22158
	public static readonly string SHADER_GPUI_BILLBOARD_2D_RENDERER_TREE = "GPUInstancer/Billboard/2DRendererTree";

	// Token: 0x0400568F RID: 22159
	public static readonly string SHADER_GPUI_BILLBOARD_2D_RENDERER_TREECREATOR = "GPUInstancer/Billboard/2DRendererTreeCreator";

	// Token: 0x04005690 RID: 22160
	public static readonly string SHADER_GPUI_BILLBOARD_2D_RENDERER_SOFTOCCLUSION = "GPUInstancer/Billboard/2DRendererSoftOcclusion";

	// Token: 0x04005691 RID: 22161
	public static readonly string SHADER_GPUI_BILLBOARD_2D_RENDERER_STANDARD = "GPUInstancer/Billboard/2DRendererStandard";

	// Token: 0x04005692 RID: 22162
	public static readonly string SHADER_GPUI_BILLBOARD_ALBEDO_BAKER = "Hidden/GPUInstancer/Billboard/AlbedoBake";

	// Token: 0x04005693 RID: 22163
	public static readonly string SHADER_GPUI_BILLBOARD_NORMAL_BAKER = "Hidden/GPUInstancer/Billboard/NormalBake";

	// Token: 0x04005694 RID: 22164
	public static readonly string DEFAULT_PATH_GUID = "3ac41bd0ad94c784e83f5e717440e9ed";

	// Token: 0x04005695 RID: 22165
	public static readonly string RESOURCES_PATH = "Resources/";

	// Token: 0x04005696 RID: 22166
	public static readonly string SETTINGS_PATH = "Settings/";

	// Token: 0x04005697 RID: 22167
	public static readonly string SHADERS_PATH = "Shaders/";

	// Token: 0x04005698 RID: 22168
	public static readonly string EDITOR_TEXTURES_PATH = "Textures/Editor/";

	// Token: 0x04005699 RID: 22169
	public static readonly string NOISE_TEXTURES_PATH = "Textures/Noise/";

	// Token: 0x0400569A RID: 22170
	public static readonly string GPUI_SETTINGS_DEFAULT_NAME = "GPUInstancerSettings";

	// Token: 0x0400569B RID: 22171
	public static readonly string SHADER_BINDINGS_DEFAULT_NAME = "GPUInstancerShaderBindings";

	// Token: 0x0400569C RID: 22172
	public static readonly string BILLBOARD_ATLAS_BINDINGS_DEFAULT_NAME = "GPUInstancerBillboardAtlasBindings";

	// Token: 0x0400569D RID: 22173
	public static readonly string SHADER_VARIANT_COLLECTION_DEFAULT_NAME = "GPUIShaderVariantCollection";

	// Token: 0x0400569E RID: 22174
	public static readonly string PROTOTYPES_TERRAIN_PATH = "PrototypeData/Terrain/";

	// Token: 0x0400569F RID: 22175
	public static readonly string PROTOTYPES_PREFAB_PATH = "PrototypeData/Prefab/";

	// Token: 0x040056A0 RID: 22176
	public static readonly string PROTOTYPES_BILLBOARD_TEXTURES_PATH = "PrototypeData/Billboard/Textures/";

	// Token: 0x040056A1 RID: 22177
	public static readonly string PROTOTYPES_SHADERS_PATH = "PrototypeData/Shaders/";

	// Token: 0x040056A2 RID: 22178
	public static readonly string PROTOTYPES_SERIALIZED_PATH = "PrototypeData/SerializedTransforms/";

	// Token: 0x040056A3 RID: 22179
	[NonSerialized]
	public static string String_0;

	// Token: 0x040056A4 RID: 22180
	public static readonly string DEFAULT_HEALTHY_DRY_NOISE = "Fractal_Simplex_grayscale";

	// Token: 0x040056A5 RID: 22181
	public static readonly string DEFAULT_WIND_WAVE_NOISE = "Fractal_Simplex_normal";

	// Token: 0x040056A6 RID: 22182
	public static readonly string ERRORTEXT_cameraNotFound = "Main Camera cannot be found. GPU Instancer needs either an existing camera with the \"Main Camera\" tag on the scene to autoselect it, or a manually specified camera. If you add your camera at runtime, please use the \"GPUInstancerAPI.SetCamera\" API function.";

	// Token: 0x040056A7 RID: 22183
	public static readonly int DEBUG_INFO_SIZE = 105;

	// Token: 0x0200272E RID: 10030
	public abstract class GClass1263
	{
		// Token: 0x0400E383 RID: 58243
		public static readonly int TRANSFORMATION_MATRIX_TEXTURE = Shader.PropertyToID("gpuiTransformationMatrixTexture");
	}

	// Token: 0x0200272F RID: 10031
	public abstract class GClass1264
	{
		// Token: 0x0400E384 RID: 58244
		public static readonly int TRANSFORMATION_MATRIX_BUFFER = Shader.PropertyToID("gpuiTransformationMatrix");

		// Token: 0x0400E385 RID: 58245
		public static readonly int INSTANCE_LOD_BUFFER = Shader.PropertyToID("gpuiInstanceLODData");

		// Token: 0x0400E386 RID: 58246
		public static readonly int[] TRANSFORMATION_MATRIX_APPEND_BUFFERS = new int[]
		{
			Shader.PropertyToID("gpuiTransformationMatrix_LOD0"),
			Shader.PropertyToID("gpuiTransformationMatrix_LOD1"),
			Shader.PropertyToID("gpuiTransformationMatrix_LOD2"),
			Shader.PropertyToID("gpuiTransformationMatrix_LOD3")
		};

		// Token: 0x0400E387 RID: 58247
		public static readonly int INSTANCE_DATA_BUFFER = Shader.PropertyToID("gpuiInstanceData");

		// Token: 0x0400E388 RID: 58248
		public static readonly int RENDERER_TRANSFORM_OFFSET = Shader.PropertyToID("gpuiTransformOffset");

		// Token: 0x0400E389 RID: 58249
		public static readonly int BUFFER_PARAMETER_MVP_MATRIX = Shader.PropertyToID("mvpMatrix");

		// Token: 0x0400E38A RID: 58250
		public static readonly int BUFFER_PARAMETER_MVP_MATRIX2 = Shader.PropertyToID("mvpMatrix2");

		// Token: 0x0400E38B RID: 58251
		public static readonly int BUFFER_PARAMETER_BOUNDS_CENTER = Shader.PropertyToID("boundsCenter");

		// Token: 0x0400E38C RID: 58252
		public static readonly int BUFFER_PARAMETER_BOUNDS_EXTENTS = Shader.PropertyToID("boundsExtents");

		// Token: 0x0400E38D RID: 58253
		public static readonly int BUFFER_PARAMETER_FRUSTUM_CULL_SWITCH = Shader.PropertyToID("isFrustumCulling");

		// Token: 0x0400E38E RID: 58254
		public static readonly int BUFFER_PARAMETER_HIERARCHICAL_Z_TEXTURE_SIZE = Shader.PropertyToID("hiZTxtrSize");

		// Token: 0x0400E38F RID: 58255
		public static readonly int BUFFER_PARAMETER_FRUSTUM_OFFSET = Shader.PropertyToID("frustumOffset");

		// Token: 0x0400E390 RID: 58256
		public static readonly int BUFFER_PARAMETER_MIN_VIEW_DISTANCE = Shader.PropertyToID("minDistance");

		// Token: 0x0400E391 RID: 58257
		public static readonly int BUFFER_PARAMETER_MAX_VIEW_DISTANCE = Shader.PropertyToID("maxDistance");

		// Token: 0x0400E392 RID: 58258
		public static readonly int BUFFER_PARAMETER_CAMERA_POSITION = Shader.PropertyToID("camPos");

		// Token: 0x0400E393 RID: 58259
		public static readonly int BUFFER_PARAMETER_BUFFER_SIZE = Shader.PropertyToID("bufferSize");

		// Token: 0x0400E394 RID: 58260
		public static readonly int BUFFER_PARAMETER_OCCLUSION_OFFSET = Shader.PropertyToID("occlusionOffset");

		// Token: 0x0400E395 RID: 58261
		public static readonly int BUFFER_PARAMETER_OCCLUSION_ACCURACY = Shader.PropertyToID("occlusionAccuracy");

		// Token: 0x0400E396 RID: 58262
		public static readonly int BUFFER_PARAMETER_SHADOW_DISTANCE = Shader.PropertyToID("shadowDistance");

		// Token: 0x0400E397 RID: 58263
		public static readonly int BUFFER_PARAMETER_LOD_SIZES = Shader.PropertyToID("lodSizes");

		// Token: 0x0400E398 RID: 58264
		public static readonly int BUFFER_PARAMETER_LOD_SHIFT = Shader.PropertyToID("lodShift");

		// Token: 0x0400E399 RID: 58265
		public static readonly int BUFFER_PARAMETER_LOD_APPEND_INDEX = Shader.PropertyToID("lodAppendIndex");

		// Token: 0x0400E39A RID: 58266
		public static readonly int BUFFER_PARAMETER_LOD_COUNT = Shader.PropertyToID("lodCount");

		// Token: 0x0400E39B RID: 58267
		public static readonly int BUFFER_PARAMETER_LOD_LEVEL = Shader.PropertyToID("LODLevel");

		// Token: 0x0400E39C RID: 58268
		public static readonly int BUFFER_PARAMETER_HALF_ANGLE = Shader.PropertyToID("halfAngle");

		// Token: 0x0400E39D RID: 58269
		public static readonly int BUFFER_PARAMETER_ANIMATE_CROSS_FADE = Shader.PropertyToID("animateCrossFade");

		// Token: 0x0400E39E RID: 58270
		public static readonly int BUFFER_PARAMETER_DELTA_TIME = Shader.PropertyToID("deltaTime");

		// Token: 0x0400E39F RID: 58271
		public static readonly int BUFFER_PARAMETER_FADE_LEVEL_MULTIPLIER = Shader.PropertyToID("fadeLevelMultiplier");

		// Token: 0x0400E3A0 RID: 58272
		public static readonly int BUFFER_PARAMETER_OCCLUSION_CULL_SWITCH = Shader.PropertyToID("isOcclusionCulling");

		// Token: 0x0400E3A1 RID: 58273
		public static readonly int BUFFER_PARAMETER_HIERARCHICAL_Z_TEXTURE_MAP = Shader.PropertyToID("hiZMap");

		// Token: 0x0400E3A2 RID: 58274
		public static readonly int BUFFER_PARAMETER_MIN_CULLING_DISTANCE = Shader.PropertyToID("minCullingDistance");

		// Token: 0x0400E3A3 RID: 58275
		public static readonly int BUFFER_PARAMETER_SHADOW_LOD_MAP = Shader.PropertyToID("shadowLODMap");

		// Token: 0x0400E3A4 RID: 58276
		public static readonly int BUFFER_PARAMETER_CULL_SHADOW = Shader.PropertyToID("cullShadows");
	}

	// Token: 0x02002730 RID: 10032
	public abstract class GClass1265
	{
		// Token: 0x0400E3A5 RID: 58277
		public static readonly int BUFFER_PARAMETER_MANAGED_BUFFER_DATA = Shader.PropertyToID("gpuiManagedData");

		// Token: 0x0400E3A6 RID: 58278
		public static readonly int BUFFER_PARAMETER_COMPUTE_BUFFER_START_INDEX = Shader.PropertyToID("computeBufferStartIndex");

		// Token: 0x0400E3A7 RID: 58279
		public static readonly int BUFFER_PARAMETER_COUNT = Shader.PropertyToID("count");

		// Token: 0x0400E3A8 RID: 58280
		public static readonly int BUFFER_PARAMETER_DATA_TO_SET = Shader.PropertyToID("dataToSet");
	}

	// Token: 0x02002731 RID: 10033
	public abstract class GClass1266
	{
		// Token: 0x0400E3A9 RID: 58281
		public static readonly int SOURCE_TEXTURE = Shader.PropertyToID("source");

		// Token: 0x0400E3AA RID: 58282
		public static readonly int DESTINATION_TEXTURE = Shader.PropertyToID("destination");

		// Token: 0x0400E3AB RID: 58283
		public static readonly int OFFSET_X = Shader.PropertyToID("offsetX");

		// Token: 0x0400E3AC RID: 58284
		public static readonly int SOURCE_SIZE_X = Shader.PropertyToID("sourceSizeX");

		// Token: 0x0400E3AD RID: 58285
		public static readonly int SOURCE_SIZE_Y = Shader.PropertyToID("sourceSizeY");

		// Token: 0x0400E3AE RID: 58286
		public static readonly int DESTINATION_SIZE_X = Shader.PropertyToID("destinationSizeX");

		// Token: 0x0400E3AF RID: 58287
		public static readonly int DESTINATION_SIZE_Y = Shader.PropertyToID("destinationSizeY");

		// Token: 0x0400E3B0 RID: 58288
		public static readonly int REVERSE_Z = Shader.PropertyToID("reverseZ");
	}

	// Token: 0x02002732 RID: 10034
	public abstract class GClass1267
	{
		// Token: 0x0400E3B1 RID: 58289
		public static readonly int DETAIL_MAP_DATA_BUFFER = Shader.PropertyToID("detailMapData");

		// Token: 0x0400E3B2 RID: 58290
		public static readonly int HEIGHT_MAP_DATA_BUFFER = Shader.PropertyToID("heightMapData");

		// Token: 0x0400E3B3 RID: 58291
		public static readonly int COUNTER_BUFFER = Shader.PropertyToID("counterBuffer");

		// Token: 0x0400E3B4 RID: 58292
		public static readonly int COUNT_FACTOR = Shader.PropertyToID("countFactor");

		// Token: 0x0400E3B5 RID: 58293
		public static readonly int TERRAIN_DETAIL_RESOLUTION_DATA = Shader.PropertyToID("detailResolution");

		// Token: 0x0400E3B6 RID: 58294
		public static readonly int TERRAIN_HEIGHT_RESOLUTION_DATA = Shader.PropertyToID("heightResolution");

		// Token: 0x0400E3B7 RID: 58295
		public static readonly int GRASS_START_POSITION_DATA = Shader.PropertyToID("startPosition");

		// Token: 0x0400E3B8 RID: 58296
		public static readonly int TERRAIN_SIZE_DATA = Shader.PropertyToID("terrainSize");

		// Token: 0x0400E3B9 RID: 58297
		public static readonly int DETAIL_SCALE_DATA = Shader.PropertyToID("detailScale");

		// Token: 0x0400E3BA RID: 58298
		public static readonly int DETAIL_AND_HEIGHT_MAP_SIZE_DATA = Shader.PropertyToID("detailAndHeightMapSize");

		// Token: 0x0400E3BB RID: 58299
		public static readonly int HEALTHY_DRY_NOISE_TEXTURE = Shader.PropertyToID("healthyDryNoiseTexture");

		// Token: 0x0400E3BC RID: 58300
		public static readonly int NOISE_SPREAD = Shader.PropertyToID("noiseSpread");

		// Token: 0x0400E3BD RID: 58301
		public static readonly int DETAIL_UNIQUE_VALUE = Shader.PropertyToID("detailUniqueValue");

		// Token: 0x0400E3BE RID: 58302
		public static readonly int DETAIL_DENSITY = Shader.PropertyToID("detailDensity");

		// Token: 0x0400E3BF RID: 58303
		public static readonly int DETAIL_TERRAIN_NORMAL = Shader.PropertyToID("detailTerrainNormal");
	}

	// Token: 0x02002733 RID: 10035
	public abstract class GClass1268
	{
		// Token: 0x0400E3C0 RID: 58304
		public static readonly int TREE_DATA = Shader.PropertyToID("treeData");

		// Token: 0x0400E3C1 RID: 58305
		public static readonly int TREE_SCALES = Shader.PropertyToID("treeScales");

		// Token: 0x0400E3C2 RID: 58306
		public static readonly int TERRAIN_POSITION = Shader.PropertyToID("terrainPosition");

		// Token: 0x0400E3C3 RID: 58307
		public static readonly int IS_APPLY_ROTATION = Shader.PropertyToID("isApplyRotation");

		// Token: 0x0400E3C4 RID: 58308
		public static readonly int IS_APPLY_TERRAIN_HEIGHT = Shader.PropertyToID("isApplyTerrainHeight");

		// Token: 0x0400E3C5 RID: 58309
		public static readonly int PROTOTYPE_INDEX = Shader.PropertyToID("prototypeIndex");
	}

	// Token: 0x02002734 RID: 10036
	public abstract class GClass1269
	{
		// Token: 0x0400E3C6 RID: 58310
		public static readonly int BUFFER_PARAMETER_POSITION_OFFSET = Shader.PropertyToID("positionOffset");

		// Token: 0x0400E3C7 RID: 58311
		public static readonly int BUFFER_PARAMETER_MODIFIER_TRANSFORM = Shader.PropertyToID("modifierTransform");

		// Token: 0x0400E3C8 RID: 58312
		public static readonly int BUFFER_PARAMETER_MODIFIER_RADIUS = Shader.PropertyToID("modifierRadius");

		// Token: 0x0400E3C9 RID: 58313
		public static readonly int BUFFER_PARAMETER_MODIFIER_HEIGHT = Shader.PropertyToID("modifierHeight");

		// Token: 0x0400E3CA RID: 58314
		public static readonly int BUFFER_PARAMETER_MODIFIER_AXIS = Shader.PropertyToID("modifierAxis");
	}
}
