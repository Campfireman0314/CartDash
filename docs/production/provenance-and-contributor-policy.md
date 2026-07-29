# Cart Dash Provenance And Contributor Policy

Status: canonical production policy  
Last updated: 2026-07-29  
Scope: photographs, recordings, music, code, models, textures, animation, fonts,
external assets, contributor permission, privacy, attribution, and release approval.

## 1. Policy

Every asset and contribution must have a traceable source, usable permission or
license, and credit decision before entering a release build. A useful file without a
clear history is not a release-ready asset.

The project owner's approval establishes this policy. It does not grant rights on
behalf of friends, performers, photographers, employers, marketplace creators, or
people visible or audible in source material. Obtain permission from each relevant
rights holder.

## 2. Covered Material

This policy applies to:

- photographs, scans, video, field recordings, and map or street references;
- voice performances, music, stems, samples, impulse responses, and sound effects;
- models, textures, materials, rigs, animation, fonts, icons, UI assets, and VFX;
- purchased packs, free libraries, open-source code, plugins, and generated output;
- commissioned work and informal contributions from friends;
- modified, traced, retopologized, resampled, or otherwise derivative material.

Temporary blockout content must still record its source and intended replacement. A
`temporary` label is not permission to lose provenance.

## 3. Asset Register

Maintain a machine-readable asset register before production ingestion. Each entry
must include, where applicable:

| Field | Meaning |
| --- | --- |
| `asset_id` | Stable project identifier. |
| `path` | Current repository or managed-source location. |
| `category` | Model, texture, photo, voice, music, SFX, font, code, and so on. |
| `title` | Human-readable asset or contribution name. |
| `creator` | Legal name, credited name, or documented pseudonym. |
| `source` | Original URL, purchase record, commission, capture session, or repository. |
| `acquired_on` | Acquisition, creation, or recording date. |
| `license` | Exact license, contract, release, or ownership basis. |
| `license_evidence` | Stored receipt, license text, email, signed release, or snapshot. |
| `allowed_uses` | Commercial use, modification, redistribution, platform, territory, term. |
| `attribution` | Required wording or explicit `none`. |
| `modifications` | Reduction, cropping, retopology, processing, editing, or derivative work. |
| `privacy_review` | Required, passed, not applicable, or blocked. |
| `ai_restrictions` | Training, cloning, generation, and reuse permissions. |
| `build_status` | Reference-only, blockout, review, approved, replacement-required, blocked. |
| `owner` | Person responsible for resolving questions and maintaining the entry. |

Do not treat a filename, download folder, chat message, or memory as license evidence.

## 4. Real-Location Reference

The technology-park reference informs morphology and atmosphere, not literal
reconstruction.

Before any real-location photograph, video, or recording enters the repository:

- remove or irreversibly obscure identifiable faces;
- remove license plates and vehicle identifiers;
- remove employee badges, QR codes, phone numbers, and personal documents;
- remove company names, logos, screen content, Wi-Fi details, access codes, and unique
  security information;
- remove real official insignia and case-specific documents;
- exclude private interiors, restricted areas, or material captured against posted or
  contractual rules;
- record who captured it, when, where at a safe level of precision, and for what use;
- mark it `reference-only` unless its license and privacy review permit transformation
  into a shipped asset.

Fictionalize topology, facades, signs, brands, plates, insignia, announcements, and
unique park details in derived art. De-identification is an artistic requirement as
well as a privacy safeguard.

## 5. Voice And Performance

Obtain a release from every identifiable performer before recording is approved for a
build. The release must state:

- the project and role or recording session;
- commercial game, trailer, store, festival, press, archive, and patch use as agreed;
- editing, processing, localization timing, and excerpt permissions;
- compensation or explicit volunteer terms;
- credited name, pseudonym, or anonymity preference;
- withdrawal and replacement terms before and after public release;
- storage access and retention expectations;
- an explicit prohibition on AI training, voice cloning, synthetic voice generation,
  and reuse outside Cart Dash unless separately authorized in writing.

Do not infer consent to cloning or model training from consent to perform in the game.
Do not upload raw performances to third-party generative services without a separate,
specific agreement.

Record male and female protagonist sessions under equivalent terms. Friends helping
informally receive the same documentation and credit care as paid contractors.

## 6. Music And Sound Libraries

- Preserve composer agreements, performer releases, sample-library terms, and cue-sheet
  ownership separately.
- Confirm that every sample permits commercial interactive use and redistribution only
  as part of the game mix.
- Store WAV masters and non-destructive session exports where ownership permits.
- Record every field-recording location and participant risk; remove intelligible
  bystander speech unless released or deliberately staged.
- Do not assume a streaming-platform upload or a `royalty-free` label grants game use.
- Keep placeholder audio on a replacement register and prevent unapproved placeholders
  from shipping.

## 7. External Assets, Fonts, And Code

- Prefer licenses with clear commercial modification rights and manageable attribution.
- Preserve the exact license version and acquisition evidence. Web pages can change.
- Verify seat, project, platform, and redistribution restrictions for marketplace
  assets.
- Verify font embedding and localization coverage, including Simplified Chinese,
  English, Russian, and Japanese.
- Track source-code and plugin licenses independently from art licenses.
- Do not rip assets from games, maps, films, social media, or proprietary applications.
- Do not assume heavy modification removes the source license or creates clean ownership.

Kenney and other current blockout assets remain subject to their exact licenses and an
explicit adopt-or-replace decision.

## 8. Generated Material

Generated output is not automatically approved.

- Record the tool, model or service, date, prompt or transformation purpose, source
  inputs, and applicable service terms.
- Do not use private, unreleased, or contributor-owned material as generation input
  without permission covering that use.
- Review output for recognizable brands, people, copyrighted characters, copied asset
  fragments, and incompatible style residue.
- Mark uncertain output `blocked` or `reference-only` until reviewed.
- Preserve human authorship and modification notes needed for platform or legal review.

## 9. Repository And Build Gates

An asset may enter ordinary development with `blockout` or `reference-only` status when
that status is visible and tracked. It may enter a public or release build only when:

1. its register entry is complete;
2. license evidence is stored in the designated legal or production location;
3. privacy review has passed where applicable;
4. required attribution is present in the credits source;
5. contributor releases are complete;
6. AI restrictions and reuse terms are recorded;
7. modifications and dependencies are traceable;
8. its status is `approved`.

Build validation should fail on blocked, unknown, or replacement-required assets in a
release manifest. Development builds should report them clearly rather than silently
accepting them.

## 10. Credits

- Credit every contributor according to their agreement, including volunteers.
- Permit pseudonyms and requested anonymity.
- Keep roles accurate; do not collapse performers, composers, field recordists,
  translators, and asset creators into an undifferentiated thanks list.
- Maintain credits from the same asset and contributor records used for build approval.
- Preserve required third-party license notices in the shipped distribution.

## 11. Incident Procedure

When provenance, privacy, or permission is uncertain:

1. remove the asset from release manifests without deleting evidence;
2. mark it `blocked` and identify the owner;
3. preserve the questioned source, license snapshot, and communication privately;
4. replace the asset or obtain corrected permission;
5. re-run privacy, credit, and build review;
6. document the resolution in the register.

Do not solve uncertainty by renaming, re-exporting, or lightly editing the asset.
