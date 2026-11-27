; Assembly listing for method IsraelLot.SimdJson.ProjectionReader:StudyMask(int):ulong:this (FullOpts)
; Emitting BLENDED_CODE for generic X64 + VEX + EVEX on Unix
; FullOpts code
; optimized code
; rsp based frame
; partially interruptible
; No PGO data
; 0 inlinees with PGO data; 9 single block inlinees; 4 inlinees without PGO data

G_M000_IG01:                ;; offset=0x0000
       sub      rsp, 120
 
G_M000_IG02:                ;; offset=0x0004
       mov      rax, bword ptr [rdi]
       movsxd   rcx, esi
       vmovups  zmm0, zmmword ptr [rax+rcx]
       vpmaxub  zmm0, zmm0, zmmword ptr [reloc @RWD00]
       vbroadcastf128 ymm1, xmmword ptr [reloc @RWD64]
       vmovups  zmm2, zmmword ptr [rsp]
       vinsertf32x8 zmm2, zmm2, ymm1, 0
       vinsertf32x8 zmm1, zmm2, ymm1, 1
       vpshufb  zmm1, zmm1, zmm0
       vpcmpeqb k1, zmm1, zmm0
       kmovq    rax, k1
 
G_M000_IG03:                ;; offset=0x004A
       vzeroupper 
       add      rsp, 120
       ret      
 
RWD00  	dq	1F1F1F1F1F1F1F1Fh, 1F1F1F1F1F1F1F1Fh, 1F1F1F1F1F1F1F1Fh, 1F1F1F1F1F1F1F1Fh, 1F1F1F1F1F1F1F1Fh, 1F1F1F1F1F1F1F1Fh, 1F1F1F1F1F1F1F1Fh, 1F1F1F1F1F1F1F1Fh
RWD64  	dq	0000000000220000h, 1F00005C00000000h

; Total bytes of code 82

