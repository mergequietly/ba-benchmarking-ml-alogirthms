{
  description = "ASCSR+ .NET 5 flake";

  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-21.11";
  };

  outputs = { self, nixpkgs }: {
    devShells.x86_64-linux.default =
      let
        pkgs = import nixpkgs { system = "x86_64-linux"; };
      in pkgs.mkShell {
        buildInputs = [
          pkgs.dotnetCorePackages.sdk_5_0
          pkgs.dotnetCorePackages.runtime_5_0
        ];
      };
  };
}
