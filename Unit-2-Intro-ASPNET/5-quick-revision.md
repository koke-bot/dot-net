# Unit 2: quick revision

Read this the night before and on exam morning.

- **Flow:** source → compiler → MSIL + metadata (assembly) → CLR/JIT → native code → CPU.
- **CLR** runs code: JIT, garbage collection, security, exceptions, threads.
- **CLI** (Infrastructure) = the specification. **.NET CLI** = the `dotnet` command. Do not mix them up.
- **CTS** = common data types. **CLS** = common language rules.
- **Design principles:** interoperability, language independence, portability, simple deployment, security, memory management.
- **.NET Framework** = Windows only. **.NET Core/.NET** = cross-platform, open source. **Mono** = cross-platform, used for mobile and Unity.
- **Commands:** `new`, `restore`, `build`, `run`, `test`, `publish`.
- **Testing:** Arrange, Act, Assert. `[Fact]` = one case, `[Theory]` = many cases.
- **Framework-dependent** = small, needs runtime. **Self-contained** = large, carries the runtime.
