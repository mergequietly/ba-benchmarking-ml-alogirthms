{
  description = "Python scikit-learn training flake";

  # This is commit that the system drivers are currently built from.
  inputs.nixpkgs.url =
    "github:NixOS/nixpkgs/nixos-unstable";

  outputs = inputs@{ self, nixpkgs }:

    let
      system = "x86_64-linux";
      pkgs = import nixpkgs {
        inherit system;
        config.allowUnfree = true;
      };

      pythonStr = "python311";
      python = pkgs.${pythonStr};

    in rec {

      devShell.${system} = pkgs.mkShell {

        venvDir = "./.venv";

        postShellHook = ''export LD_LIBRARY_PATH="${
            pkgs.lib.makeLibraryPath [
              pkgs.stdenv.cc.cc
              pkgs.zlib
            ]
          }:$LD_LIBRARY_PATH"
          unset SOURCE_DATE_EPOCH'';

        postVenvCreation = ''
          unset SOURCE_DATE_EPOCH
          pip install -r requirements.txt
        '';

        buildInputs = [
          python.pkgs.python
          python.pkgs.venvShellHook
        ];
      };

    };
}


