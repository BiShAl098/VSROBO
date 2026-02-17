// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class VSROBO : ModuleRules
{
	public VSROBO(ReadOnlyTargetRules Target) : base(Target)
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
			"VSROBO",
			"VSROBO/Variant_Platforming",
			"VSROBO/Variant_Platforming/Animation",
			"VSROBO/Variant_Combat",
			"VSROBO/Variant_Combat/AI",
			"VSROBO/Variant_Combat/Animation",
			"VSROBO/Variant_Combat/Gameplay",
			"VSROBO/Variant_Combat/Interfaces",
			"VSROBO/Variant_Combat/UI",
			"VSROBO/Variant_SideScrolling",
			"VSROBO/Variant_SideScrolling/AI",
			"VSROBO/Variant_SideScrolling/Gameplay",
			"VSROBO/Variant_SideScrolling/Interfaces",
			"VSROBO/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
