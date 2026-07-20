# MediScan Platform — Database Design

## Entity Relationship Overview

```mermaid
erDiagram
    USERS ||--o| USER_PROFILES : has
    USERS ||--o| DOCTOR_PROFILES : has
    USERS ||--o{ USER_ROLES : has
    ROLES ||--o{ USER_ROLES : assigned
    ROLES ||--o{ ROLE_PERMISSIONS : has
    PERMISSIONS ||--o{ ROLE_PERMISSIONS : granted
    USERS ||--o{ REFRESH_TOKENS : has
    USERS ||--o| WORKSPACES : owns
    PRODUCTS ||--o{ QR_REGISTRATION_CODES : has
    QR_REGISTRATION_CODES ||--o| USERS : registers
    WORKSPACES ||--o{ FOLDERS : contains
    FOLDERS ||--o{ FOLDERS : parent
    FOLDERS ||--o{ ANALYSES : contains
    FOLDERS ||--o{ FOLDER_SHARES : shared
    USERS ||--o{ ANALYSES : creates
    PRODUCTS ||--o{ ANALYSES : type
    PRODUCTS ||--o{ MEDICAL_PARAMETERS : defines
    PRODUCTS ||--o{ REFERENCE_IMAGES : has
    ANALYSES ||--o{ ANALYSIS_IMAGES : has
    ANALYSES ||--o{ ANALYSIS_RESULTS : produces
    ANALYSES ||--o| ANALYSIS_REPORTS : generates
    ANALYSES ||--o| AI_ANALYSIS_RESULTS : optional
    ANALYSIS_IMAGES ||--o{ COLOR_ANALYSIS_DATA : has
    MEDICAL_PARAMETERS ||--o{ ANALYSIS_RESULTS : measured
    DOCTOR_PROFILES ||--o{ DOCTOR_DOCUMENTS : uploads
    DOCTOR_PROFILES ||--o{ DOCTOR_ACCESS_REQUESTS : sends
    USERS ||--o{ DOCTOR_ACCESS_REQUESTS : receives
    CHAT_ROOMS ||--o{ CHAT_PARTICIPANTS : has
    CHAT_ROOMS ||--o{ CHAT_MESSAGES : contains
    USERS ||--o{ USER_SUBSCRIPTIONS : has
    SUBSCRIPTION_PLANS ||--o{ USER_SUBSCRIPTIONS : plan
    USERS ||--o{ NOTIFICATIONS : receives
    INVESTORS ||--o{ INVESTMENT_PROPOSALS : submits
    INVESTMENT_PROPOSALS ||--o{ INVESTMENT_CONTRACTS : has
    PRODUCTS ||--o{ TRAINING_MODULES : has
    TRAINING_MODULES ||--o{ TRAINING_CONTENTS : contains
```

## Table Summary (42 Tables)

| # | Table | Description | Key Indexes |
|---|-------|-------------|-------------|
| 1 | users | Core accounts | username, email, phone_number |
| 2 | roles | RBAC roles | normalized_name (unique) |
| 3 | permissions | Granular permissions | module+action (unique) |
| 4 | user_roles | User-role mapping | user_id, role_id |
| 5 | role_permissions | Role-permission mapping | role_id, permission_id |
| 6 | refresh_tokens | JWT refresh tokens | token_hash, user_id |
| 7 | otp_codes | OTP verification | phone_number, purpose |
| 8 | qr_registration_codes | Product QR codes | code (unique), product_id |
| 9 | workspaces | User private workspaces | owner_user_id |
| 10 | user_profiles | Extended profile | user_id (unique), national_id_hash |
| 11 | doctor_profiles | Doctor credentials | user_id (unique), license_number |
| 12 | doctor_documents | Verification docs | doctor_profile_id |
| 13 | doctor_access_requests | Access requests | doctor_profile_id, patient_user_id |
| 14 | doctor_patient_access | Granted access | doctor_profile_id, patient_user_id |
| 15 | products | Medical products | slug (unique) |
| 16 | product_specifications | Product specs | product_id |
| 17 | product_gallery_items | Product images | product_id |
| 18 | product_applications | Use cases | product_id |
| 19 | medical_parameters | Test parameters | product_id, code |
| 20 | reference_images | Master reference | product_id, is_active |
| 21 | folders | Analysis folders | workspace_id, parent_folder_id |
| 22 | folder_shares | Shared folders | folder_id, shared_with_user_id |
| 23 | analyses | Analysis sessions | user_id, folder_id, status |
| 24 | analysis_images | Captured images | analysis_id |
| 25 | color_analysis_data | Color space data | analysis_image_id |
| 26 | analysis_results | Parameter values | analysis_id, medical_parameter_id |
| 27 | analysis_reports | Generated reports | analysis_id (unique) |
| 28 | ai_analysis_results | AI diagnostics | analysis_id (unique) |
| 29 | chat_rooms | Chat rooms | type, last_message_at |
| 30 | chat_participants | Room members | chat_room_id, user_id |
| 31 | chat_messages | Messages | chat_room_id, created_at |
| 32 | call_sessions | WebRTC calls | initiator_id, status |
| 33 | call_participants | Call members | call_session_id, user_id |
| 34 | subscription_plans | Available plans | plan_type |
| 35 | user_subscriptions | Active subscriptions | user_id, status |
| 36 | payments | Payment records | user_id, transaction_id |
| 37 | training_modules | Training content | product_id |
| 38 | training_contents | Module items | module_id |
| 39 | website_articles | CMS articles | slug, language |
| 40 | website_pages | Static pages | slug, language |
| 41 | investors | Investor registry | email |
| 42 | investment_proposals | Proposals | investor_id, status |
| 43 | investment_contracts | Signed contracts | proposal_id |
| 44 | notifications | Push/in-app | user_id, is_read |
| 45 | audit_logs | Security audit | user_id, entity_type, created_at |
| 46 | sync_queue_items | Offline sync | user_id, is_processed |
| 47 | system_settings | Config key-value | key (unique) |
| 48 | email_templates | Email templates | name, language |
| 49 | app_releases | APK versions | platform, version_code |

## Constraints

- All tables use UUID primary keys (`uuid` / `gen_random_uuid()`)
- Soft delete via `is_deleted` + `deleted_at` on all entities
- Audit columns: `created_at`, `updated_at`, `created_by`, `updated_by`
- Foreign keys use `ON DELETE RESTRICT` (except cascade for child collections)
- National ID stored as hash + encrypted value (never plain text in logs)

## Performance Indexes

```sql
CREATE INDEX idx_analyses_user_status ON analyses(user_id, status) WHERE NOT is_deleted;
CREATE INDEX idx_analyses_folder ON analyses(folder_id) WHERE NOT is_deleted;
CREATE INDEX idx_chat_messages_room_created ON chat_messages(chat_room_id, created_at DESC);
CREATE INDEX idx_notifications_user_unread ON notifications(user_id) WHERE NOT is_read;
CREATE INDEX idx_sync_queue_pending ON sync_queue_items(user_id) WHERE NOT is_processed;
CREATE INDEX idx_audit_logs_entity ON audit_logs(entity_type, entity_id, created_at DESC);
CREATE INDEX idx_refresh_tokens_hash ON refresh_tokens(token_hash) WHERE revoked_at IS NULL;
```

*Document Version: 1.0.0*
