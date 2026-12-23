#if UNITY_EDITOR && UNITY_IOS
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;


public class BuildPostProcessor
{
	[PostProcessBuildAttribute(1)]
	public static void OnPostProcessBuild(BuildTarget target, string path)
	{
		if (target == BuildTarget.iOS)
		{
			// Read.
			string projectPath = PBXProject.GetPBXProjectPath(path);
			PBXProject project = new PBXProject();
			project.ReadFromFile(projectPath);
			string targetGUID = project.GetUnityMainTargetGuid();

			AddFrameworks(project, targetGUID);

			// Write.
			project.WriteToFile(projectPath);
		}
	}

	static void AddFrameworks(PBXProject project, string targetGUID)
	{
		// Frameworks (eppz! Photos, Google Analytics).
		//project.AddFrameworkToProject(targetGUID, "MessageUI.framework", false);
		//project.AddFrameworkToProject(targetGUID, "AdSupport.framework", false);
		//project.AddFrameworkToProject(targetGUID, "CoreData.framework", false);
		//project.AddFrameworkToProject(targetGUID, "SystemConfiguration.framework", false);
		//project.AddFrameworkToProject(targetGUID, "libz.dylib", false);
		//project.AddFrameworkToProject(targetGUID, "libsqlite3.tbd", false);

		// Add `-ObjC` to "Other Linker Flags".
		project.AddBuildProperty(targetGUID, "OTHER_LDFLAGS", "-ObjC");
		project.AddBuildProperty(targetGUID, "SWIFT_VERSION", "5.0");
	}
}
#endif
