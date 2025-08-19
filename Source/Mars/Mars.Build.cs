// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Mars : ModuleRules
{
	public Mars(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Mars",
			"Mars/Variant_Platforming",
			"Mars/Variant_Platforming/Animation",
			"Mars/Variant_Combat",
			"Mars/Variant_Combat/AI",
			"Mars/Variant_Combat/Animation",
			"Mars/Variant_Combat/Gameplay",
			"Mars/Variant_Combat/Interfaces",
			"Mars/Variant_Combat/UI",
			"Mars/Variant_SideScrolling",
			"Mars/Variant_SideScrolling/AI",
			"Mars/Variant_SideScrolling/Gameplay",
			"Mars/Variant_SideScrolling/Interfaces",
			"Mars/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
