# Arcadis AutoCAD Application Template

This template is for building custom plugins for AutoCAD / AutoCAD Civil3D using the DEAS 3 Framework.

# DEAS 3 Requirements

DEAS 3 does not force the developer to use any especial internal package but there a few basic requirements for how your code is organized:

__1- Project must use the .NET SDK project style__

The old ".Net Framework" project style is not supported. Starting on AutoCAD 2025 the AutoCAD API works on ".NET" so developers would have to migrate old projects to the new SDK project style anyway. Notice the .NET SDK project style can compile to old ".Net Framework" versions without problem.

More information about the SDK project style can be found [here](https://learn.microsoft.com/en-us/dotnet/core/project-sdk/overview).

__2- A build configuration must be defined for each supported AutoCAD version__

In order to ensure a plugin is compatible with multiple AutoCAD versions developers must define a proper build configuration for each version. In this configuration several parameters can be defined such as the version of .NET, the version of the AutoCAD API etc.
The .csproj file of this project contains an example of how to configure a project to be compatible with AutoCAD 2020 to 2025:

![image](https://github.com/user-attachments/assets/f8969762-3fbb-43ae-9bf8-6f0768026b93)


__3- A plugin should not build any UI itself__

The different tools in a plugin may be combined with others in a workspace, for this reason DEAS will generate the proper UI (Tabs, panels, buttons etc.), because of this the plugins must not create UI elements in any of the release build configurations. In the provided example the "Debug" configuration does built its own UI, this allows the developer to easily run and debug their code outside of DEAS:

![image](https://github.com/user-attachments/assets/16968b90-7c20-452d-b2df-49cd2013add7)

