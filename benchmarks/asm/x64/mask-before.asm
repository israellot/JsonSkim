; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:StudyMask(int):ulong:this (FullOpts)
; Emitting BLENDED_CODE for generic X64 + VEX + EVEX on Unix
; FullOpts code
; optimized code
; rsp based frame
; partially interruptible
; No PGO data
; 0 inlinees with PGO data; 5 single block inlinees; 1 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
 
G_M000_IG02:                ;; offset=0x0000
       mov      rax, bword ptr [rdi]
       movsxd   rcx, esi
       vmovups  xmm0, xmmword ptr [rax+rcx]
       lea      ecx, [rsi+0x10]
       movsxd   rcx, ecx
       vmovups  xmm1, xmmword ptr [rax+rcx]
       lea      ecx, [rsi+0x20]
       movsxd   rcx, ecx
       vmovups  xmm2, xmmword ptr [rax+rcx]
       add      esi, 48
       movsxd   rcx, esi
       vmovups  xmm3, xmmword ptr [rax+rcx]
       vbroadcastss xmm4, dword ptr [reloc @RWD00]
       vpcmpeqb k1, xmm4, xmm0
       vbroadcastss xmm5, dword ptr [reloc @RWD04]
       vpcmpeqb k2, xmm5, xmm0
       korw     k1, k1, k2
       vbroadcastss xmm6, dword ptr [reloc @RWD08]
       vpcmpltub k2, xmm0, xmm6
       korw     k1, k1, k2
       kmovw    eax, k1
       vpcmpeqb k1, xmm4, xmm1
       vpcmpeqb k2, xmm5, xmm1
       korw     k1, k1, k2
       vpcmpltub k2, xmm1, xmm6
       korw     k1, k1, k2
       kmovw    ecx, k1
       shl      rcx, 16
       or       rax, rcx
       vpcmpeqb k1, xmm4, xmm2
       vpcmpeqb k2, xmm5, xmm2
       korw     k1, k1, k2
       vpcmpltub k2, xmm2, xmm6
       korw     k1, k1, k2
       kmovw    ecx, k1
       shl      rcx, 32
       or       rax, rcx
       vpcmpeqb k1, xmm4, xmm3
       vpcmpeqb k2, xmm5, xmm3
       korw     k1, k1, k2
       vpcmpltub k2, xmm3, xmm6
       korw     k1, k1, k2
       kmovw    ecx, k1
       shl      rcx, 48
       or       rax, rcx
 
G_M000_IG03:                ;; offset=0x00D8
       ret      
 
RWD00  	dd	22222222h		; 2.19732e-18
RWD04  	dd	5C5C5C5Ch		; 2.48104e+17
RWD08  	dd	20202020h		; 1.35632e-19

; Total bytes of code 217

