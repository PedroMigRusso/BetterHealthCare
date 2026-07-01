using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BetterHealthCareAPI.Migrations
{
    /// <inheritdoc />
    public partial class V2_ClinicalModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EpisodeId",
                table: "MedicalFiles",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HealthProfessionals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CardNumber = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthProfessionals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IcpcCodes",
                columns: table => new
                {
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<char>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IcpcCodes", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "HealthProblems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PatientId = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IcpcCode = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthProblems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthProblems_IcpcCodes_IcpcCode",
                        column: x => x.IcpcCode,
                        principalTable: "IcpcCodes",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HealthProblems_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Episodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PatientId = table.Column<int>(type: "INTEGER", nullable: false),
                    HealthProblemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedById = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Episodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Episodes_HealthProblems_HealthProblemId",
                        column: x => x.HealthProblemId,
                        principalTable: "HealthProblems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Episodes_HealthProfessionals_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "HealthProfessionals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Episodes_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Soaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EpisodeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Subjective = table.Column<string>(type: "TEXT", nullable: false),
                    Objective = table.Column<string>(type: "TEXT", nullable: false),
                    Assessment = table.Column<string>(type: "TEXT", nullable: false),
                    Plan = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Soaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Soaps_Episodes_EpisodeId",
                        column: x => x.EpisodeId,
                        principalTable: "Episodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "IcpcCodes",
                columns: new[] { "Code", "Category", "Description" },
                values: new object[,]
                {
                    { "A01", 'A', "Pain general/multiple sites" },
                    { "A02", 'A', "Chills" },
                    { "A03", 'A', "Fever" },
                    { "A04", 'A', "Weakness/tiredness general" },
                    { "A06", 'A', "Fainting/syncope" },
                    { "A10", 'A', "Chest pain general" },
                    { "A11", 'A', "Chest pain NOS" },
                    { "A70", 'A', "Tuberculosis" },
                    { "A76", 'A', "Viral disease NOS" },
                    { "A78", 'A', "Infectious disease NOS" },
                    { "A80", 'A', "Trauma/injury NOS" },
                    { "A90", 'A', "Congenital anomaly NOS" },
                    { "A91", 'A', "Abnormal result investigation NOS" },
                    { "A97", 'A', "No disease" },
                    { "B02", 'B', "Lymph gland(s) enlarged/painful" },
                    { "B04", 'B', "Blood symptom/complaint NOS" },
                    { "B70", 'B', "Leukaemia" },
                    { "B71", 'B', "Lymphoma" },
                    { "B72", 'B', "Hodgkin's disease" },
                    { "B73", 'B', "Leukaemia" },
                    { "B74", 'B', "Malignant neoplasm blood NOS" },
                    { "B75", 'B', "Benign neoplasm blood/lymph" },
                    { "B76", 'B', "Hereditary haemolytic anaemia" },
                    { "B77", 'B', "Sickle-cell anaemia" },
                    { "B78", 'B', "Hereditary bleeding disorder" },
                    { "B80", 'B', "Iron deficiency anaemia" },
                    { "B81", 'B', "Anaemia vitamin B12/folate deficiency" },
                    { "B82", 'B', "Anaemia other/NOS" },
                    { "B83", 'B', "Purpura/coagulation defect" },
                    { "B87", 'B', "Spleen disease" },
                    { "B90", 'B', "HIV-infection/AIDS" },
                    { "B99", 'B', "Blood/immune disease NOS" },
                    { "D01", 'D', "Abdominal pain/cramps general" },
                    { "D02", 'D', "Abdominal pain epigastric" },
                    { "D03", 'D', "Heartburn" },
                    { "D06", 'D', "Abdominal pain localised NOS" },
                    { "D10", 'D', "Vomiting" },
                    { "D11", 'D', "Diarrhoea" },
                    { "D13", 'D', "Jaundice" },
                    { "D14", 'D', "Rectal/anal pain" },
                    { "D19", 'D', "Teeth/gum symptom/complaint" },
                    { "D70", 'D', "Gastrointestinal infection" },
                    { "D73", 'D', "Malignant neoplasm colon/rectum" },
                    { "D74", 'D', "Malignant neoplasm stomach" },
                    { "D80", 'D', "Mouth/tongue/lip disease" },
                    { "D84", 'D', "Oesophageal disease" },
                    { "D85", 'D', "Duodenal ulcer" },
                    { "D86", 'D', "Peptic ulcer NOS" },
                    { "D87", 'D', "Stomach function disorder" },
                    { "D90", 'D', "Hernia inguinal" },
                    { "D91", 'D', "Hernia hiatus" },
                    { "D92", 'D', "Diverticular disease" },
                    { "D93", 'D', "Irritable bowel syndrome" },
                    { "D94", 'D', "Chronic enteritis/ulcerative colitis" },
                    { "D95", 'D', "Anal fissure/perianal abscess" },
                    { "D96", 'D', "Worms/other intestinal parasites" },
                    { "D97", 'D', "Liver disease NOS" },
                    { "D98", 'D', "Cholecystitis/cholelithiasis" },
                    { "D99", 'D', "Digestive disease NOS" },
                    { "F01", 'F', "Eye pain" },
                    { "F02", 'F', "Red eye" },
                    { "F03", 'F', "Eye discharge" },
                    { "F05", 'F', "Visual disturbance" },
                    { "F70", 'F', "Conjunctivitis" },
                    { "F71", 'F', "Malignant neoplasm eye/adnexa" },
                    { "F73", 'F', "Glaucoma" },
                    { "F74", 'F', "Cataract" },
                    { "F75", 'F', "Retinal disorder" },
                    { "F91", 'F', "Refractive error" },
                    { "F92", 'F', "Cataract" },
                    { "F99", 'F', "Eye/adnexa disease NOS" },
                    { "H01", 'H', "Ear pain/earache" },
                    { "H02", 'H', "Hearing complaint" },
                    { "H03", 'H', "Tinnitus" },
                    { "H05", 'H', "Ear discharge" },
                    { "H70", 'H', "Otitis externa" },
                    { "H71", 'H', "Acute otitis media" },
                    { "H72", 'H', "Serous otitis media" },
                    { "H74", 'H', "Chronic otitis media" },
                    { "H81", 'H', "Excessive ear wax" },
                    { "H82", 'H', "Vertiginous syndrome" },
                    { "H83", 'H', "Eustachian tube dysfunction" },
                    { "H99", 'H', "Ear disease NOS" },
                    { "K01", 'K', "Heart pain" },
                    { "K02", 'K', "Pressure/tightness of heart" },
                    { "K03", 'K', "Cardiovascular pain NOS" },
                    { "K04", 'K', "Palpitations/awareness of heart" },
                    { "K05", 'K', "Irregular heartbeat" },
                    { "K06", 'K', "Prominent veins" },
                    { "K22", 'K', "Risk factor cardiovascular disease" },
                    { "K70", 'K', "Infection of circulatory system" },
                    { "K74", 'K', "Ischaemic heart disease without angina" },
                    { "K75", 'K', "Acute myocardial infarction" },
                    { "K76", 'K', "Ischaemic heart disease NOS" },
                    { "K77", 'K', "Heart failure" },
                    { "K78", 'K', "Atrial fibrillation/flutter" },
                    { "K80", 'K', "Cardiac arrhythmia NOS" },
                    { "K81", 'K', "Heart murmur NOS" },
                    { "K82", 'K', "Pulmonary heart disease" },
                    { "K83", 'K', "Heart valve disease NOS" },
                    { "K84", 'K', "Heart disease NOS" },
                    { "K85", 'K', "Elevated blood pressure" },
                    { "K86", 'K', "Hypertension uncomplicated" },
                    { "K87", 'K', "Hypertension complicated" },
                    { "K88", 'K', "Postural hypotension" },
                    { "K89", 'K', "Transient cerebral ischaemia" },
                    { "K90", 'K', "Stroke/cerebrovascular accident" },
                    { "K91", 'K', "Cerebrovascular disease NOS" },
                    { "K92", 'K', "Atherosclerosis/peripheral vascular disease" },
                    { "K93", 'K', "Pulmonary embolism" },
                    { "K94", 'K', "Phlebitis/thrombophlebitis" },
                    { "K95", 'K', "Varicose veins of leg" },
                    { "K96", 'K', "Haemorrhoids" },
                    { "K99", 'K', "Cardiovascular disease NOS" },
                    { "L01", 'L', "Neck symptom/complaint" },
                    { "L02", 'L', "Back symptom/complaint" },
                    { "L03", 'L', "Low back symptom/complaint" },
                    { "L04", 'L', "Chest symptom/complaint musculoskeletal" },
                    { "L05", 'L', "Flank/axilla symptom/complaint" },
                    { "L13", 'L', "Hip symptom/complaint" },
                    { "L14", 'L', "Leg/thigh symptom/complaint" },
                    { "L15", 'L', "Knee symptom/complaint" },
                    { "L16", 'L', "Ankle symptom/complaint" },
                    { "L17", 'L', "Foot/toe symptom/complaint" },
                    { "L70", 'L', "Infections musculoskeletal" },
                    { "L74", 'L', "Osteoarthritis of spine" },
                    { "L83", 'L', "Neck syndrome" },
                    { "L84", 'L', "Back syndrome without radiating pain" },
                    { "L86", 'L', "Back syndrome with radiating pain" },
                    { "L87", 'L', "Bursitis/tendinitis/synovitis NOS" },
                    { "L88", 'L', "Rheumatoid/seropositive arthritis" },
                    { "L89", 'L', "Osteoarthritis other" },
                    { "L91", 'L', "Fracture tibia/fibula" },
                    { "L95", 'L', "Osteoporosis" },
                    { "L99", 'L', "Musculoskeletal disease NOS" },
                    { "N01", 'N', "Headache" },
                    { "N02", 'N', "Tension headache" },
                    { "N03", 'N', "Pain face" },
                    { "N04", 'N', "Restless legs" },
                    { "N05", 'N', "Tingling fingers/feet/toes" },
                    { "N06", 'N', "Sensation disturbance NOS" },
                    { "N07", 'N', "Convulsion/seizure" },
                    { "N17", 'N', "Vertigo/dizziness" },
                    { "N70", 'N', "Poliomyelitis" },
                    { "N71", 'N', "Meningitis/encephalitis" },
                    { "N72", 'N', "Tetanus" },
                    { "N73", 'N', "Neurosyphilis" },
                    { "N74", 'N', "Peripheral neuritis/neuropathy" },
                    { "N80", 'N', "Concussion" },
                    { "N85", 'N', "Epilepsy" },
                    { "N86", 'N', "Multiple sclerosis" },
                    { "N87", 'N', "Parkinson's disease" },
                    { "N89", 'N', "Migraine" },
                    { "N90", 'N', "Cluster headache" },
                    { "N91", 'N', "Facial paralysis/Bell's palsy" },
                    { "N92", 'N', "Trigeminal neuralgia" },
                    { "N93", 'N', "Carpal tunnel syndrome" },
                    { "N94", 'N', "Peripheral neuritis NOS" },
                    { "N95", 'N', "Tension headache" },
                    { "N99", 'N', "Neurological disease NOS" },
                    { "P01", 'P', "Feeling anxious/nervous/tense" },
                    { "P02", 'P', "Acute stress reaction" },
                    { "P03", 'P', "Feeling depressed" },
                    { "P04", 'P', "Feeling/behaving irritable/angry" },
                    { "P06", 'P', "Sleep disturbance" },
                    { "P07", 'P', "Sexual desire reduced" },
                    { "P10", 'P', "Stuttering/stammering" },
                    { "P15", 'P', "Chronic alcohol abuse" },
                    { "P16", 'P', "Acute alcohol abuse" },
                    { "P17", 'P', "Tobacco abuse" },
                    { "P18", 'P', "Medication abuse" },
                    { "P19", 'P', "Drug abuse NOS" },
                    { "P70", 'P', "Dementia" },
                    { "P71", 'P', "Organic psychosis NOS" },
                    { "P72", 'P', "Schizophrenia" },
                    { "P73", 'P', "Affective psychosis" },
                    { "P74", 'P', "Anxiety disorder/anxiety state" },
                    { "P75", 'P', "Somatisation disorder" },
                    { "P76", 'P', "Depressive disorder" },
                    { "P79", 'P', "Phobia/compulsive disorder" },
                    { "P80", 'P', "Personality disorder" },
                    { "P81", 'P', "Hyperkinetic disorder" },
                    { "P82", 'P', "Post-traumatic stress disorder" },
                    { "P85", 'P', "Mental retardation" },
                    { "P98", 'P', "Psychosis NOS" },
                    { "P99", 'P', "Psychological disorder NOS" },
                    { "R01", 'R', "Pain respiratory system" },
                    { "R02", 'R', "Shortness of breath/dyspnoea" },
                    { "R03", 'R', "Wheezing" },
                    { "R04", 'R', "Breathing problem NOS" },
                    { "R05", 'R', "Cough" },
                    { "R06", 'R', "Nose bleed/epistaxis" },
                    { "R07", 'R', "Sneezing/nasal congestion" },
                    { "R08", 'R', "Nasal symptom NOS" },
                    { "R09", 'R', "Sinus symptom/complaint" },
                    { "R21", 'R', "Throat symptom/complaint" },
                    { "R25", 'R', "Sputum/phlegm abnormal" },
                    { "R70", 'R', "Upper respiratory infection acute" },
                    { "R71", 'R', "Whooping cough" },
                    { "R72", 'R', "Strep throat" },
                    { "R74", 'R', "Upper respiratory infection chronic" },
                    { "R75", 'R', "Sinusitis acute/chronic" },
                    { "R76", 'R', "Tonsillitis acute" },
                    { "R77", 'R', "Laryngitis/tracheitis acute" },
                    { "R78", 'R', "Acute bronchitis/bronchiolitis" },
                    { "R79", 'R', "Chronic bronchitis" },
                    { "R80", 'R', "Influenza" },
                    { "R81", 'R', "Pneumonia" },
                    { "R82", 'R', "Pleurisy/pleural effusion" },
                    { "R83", 'R', "Respiratory infection NOS" },
                    { "R84", 'R', "Malignant neoplasm bronchus/lung" },
                    { "R95", 'R', "Chronic obstructive pulmonary disease" },
                    { "R96", 'R', "Asthma" },
                    { "R99", 'R', "Respiratory disease NOS" },
                    { "S01", 'S', "Skin pain" },
                    { "S02", 'S', "Pruritus" },
                    { "S03", 'S', "Warts" },
                    { "S04", 'S', "Lump/swelling localised skin" },
                    { "S05", 'S', "Lumps/swellings generalised skin" },
                    { "S06", 'S', "Rash localised" },
                    { "S07", 'S', "Rash generalised" },
                    { "S08", 'S', "Skin colour change" },
                    { "S70", 'S', "Herpes zoster" },
                    { "S71", 'S', "Herpes simplex" },
                    { "S72", 'S', "Scabies/other acariasis" },
                    { "S74", 'S', "Dermatomycosis" },
                    { "S75", 'S', "Molluscum contagiosum" },
                    { "S76", 'S', "Skin infection NOS" },
                    { "S77", 'S', "Malignant neoplasm skin" },
                    { "S79", 'S', "Benign neoplasm skin" },
                    { "S80", 'S', "Sunburn" },
                    { "S82", 'S', "Eczema contact/allergic" },
                    { "S83", 'S', "Eczema NOS" },
                    { "S84", 'S', "Psoriasis" },
                    { "S85", 'S', "Seborrhoeic dermatitis" },
                    { "S86", 'S', "Acne" },
                    { "S87", 'S', "Chronic ulcer skin" },
                    { "S88", 'S', "Urticaria" },
                    { "S89", 'S', "Sweat gland disease" },
                    { "S91", 'S', "Alopecia/hair loss" },
                    { "S92", 'S', "Ingrown nail" },
                    { "S99", 'S', "Skin disease NOS" },
                    { "T01", 'T', "Excessive thirst" },
                    { "T02", 'T', "Excessive appetite" },
                    { "T03", 'T', "Loss of appetite" },
                    { "T04", 'T', "Feeding problem of adult" },
                    { "T05", 'T', "Feeding problem of infant/child" },
                    { "T07", 'T', "Weight gain" },
                    { "T08", 'T', "Weight loss" },
                    { "T10", 'T', "Growth concern" },
                    { "T70", 'T', "Endocrine infection" },
                    { "T71", 'T', "Malignant neoplasm thyroid" },
                    { "T78", 'T', "Thyroid disease NOS" },
                    { "T80", 'T', "Congenital anomaly endocrine" },
                    { "T81", 'T', "Goitre" },
                    { "T82", 'T', "Obesity" },
                    { "T83", 'T', "Overweight" },
                    { "T85", 'T', "Hyperthyroidism/thyrotoxicosis" },
                    { "T86", 'T', "Hypothyroidism/myxoedema" },
                    { "T89", 'T', "Diabetes insulin dependent" },
                    { "T90", 'T', "Diabetes non-insulin dependent" },
                    { "T91", 'T', "Vitamin/nutritional deficiency" },
                    { "T92", 'T', "Gout" },
                    { "T93", 'T', "Lipid disorder" },
                    { "T99", 'T', "Endocrine/metabolic disease NOS" },
                    { "U01", 'U', "Dysuria/painful urination" },
                    { "U02", 'U', "Urinary frequency/urgency" },
                    { "U04", 'U', "Incontinence urine" },
                    { "U05", 'U', "Urinary problem NOS" },
                    { "U06", 'U', "Haematuria" },
                    { "U07", 'U', "Urine symptom/complaint NOS" },
                    { "U13", 'U', "Prostate symptom" },
                    { "U70", 'U', "Pyelonephritis/pyelitis" },
                    { "U71", 'U', "Cystitis/urinary infection NOS" },
                    { "U75", 'U', "Malignant neoplasm kidney" },
                    { "U76", 'U', "Malignant neoplasm bladder" },
                    { "U80", 'U', "Congenital anomaly urinary" },
                    { "U85", 'U', "Benign prostatic hypertrophy" },
                    { "U88", 'U', "Glomerulonephritis/nephrotic syndrome" },
                    { "U90", 'U', "Urinary calculus" },
                    { "U95", 'U', "Urinary stress incontinence" },
                    { "U99", 'U', "Urinary disease NOS" },
                    { "W01", 'W', "Question of pregnancy" },
                    { "W02", 'W', "Fear of pregnancy" },
                    { "W03", 'W', "Antepartum bleeding" },
                    { "W05", 'W', "Pregnancy vomiting/nausea" },
                    { "W10", 'W', "Infertility/subfertility female" },
                    { "W11", 'W', "Contraception postcoital" },
                    { "W12", 'W', "Contraception NOS" },
                    { "W70", 'W', "Puerperal infection/sepsis" },
                    { "W71", 'W', "Infections complicating pregnancy" },
                    { "W75", 'W', "Malignant neoplasm complicating pregnancy" },
                    { "W78", 'W', "Pregnancy" },
                    { "W79", 'W', "Unwanted pregnancy" },
                    { "W80", 'W', "Ectopic pregnancy" },
                    { "W81", 'W', "Toxaemia of pregnancy" },
                    { "W82", 'W', "Abortion spontaneous" },
                    { "W83", 'W', "Abortion induced" },
                    { "W84", 'W', "Pregnancy at risk NOS" },
                    { "W85", 'W', "Gestational diabetes" },
                    { "W90", 'W', "Uncomplicated labour/delivery" },
                    { "W91", 'W', "Complicated labour/delivery NOS" },
                    { "W92", 'W', "Complicated delivery NOS" },
                    { "W93", 'W', "Postnatal care" },
                    { "W94", 'W', "Lactation problem" },
                    { "W95", 'W', "Benign neoplasm breast female" },
                    { "W96", 'W', "Malignant neoplasm breast female" },
                    { "W99", 'W', "Pregnancy/family planning disease NOS" },
                    { "X01", 'X', "Genital pain female" },
                    { "X02", 'X', "Menstrual pain" },
                    { "X03", 'X', "Intermenstrual pain" },
                    { "X04", 'X', "Painful intercourse female" },
                    { "X05", 'X', "Menstruation absent/scanty" },
                    { "X06", 'X', "Menstruation excessive" },
                    { "X07", 'X', "Menstruation irregular/frequent" },
                    { "X08", 'X', "Intermenstrual bleeding" },
                    { "X09", 'X', "Premenstrual symptom/complaint" },
                    { "X10", 'X', "Postponement of menstruation" },
                    { "X11", 'X', "Menopausal symptom/complaint" },
                    { "X12", 'X', "Postmenopausal bleeding" },
                    { "X13", 'X', "Postcoital bleeding" },
                    { "X14", 'X', "Vaginal discharge" },
                    { "X70", 'X', "Syphilis female genital" },
                    { "X71", 'X', "Gonorrhoea female genital" },
                    { "X72", 'X', "Genital candidiasis female" },
                    { "X73", 'X', "Trichomoniasis genital female" },
                    { "X74", 'X', "Pelvic inflammatory disease" },
                    { "X75", 'X', "Malignant neoplasm cervix" },
                    { "X76", 'X', "Malignant neoplasm uterus" },
                    { "X77", 'X', "Malignant neoplasm ovary" },
                    { "X78", 'X', "Fibroids uterine" },
                    { "X79", 'X', "Benign neoplasm genital female" },
                    { "X80", 'X', "Endometriosis" },
                    { "X81", 'X', "Premenstrual tension syndrome" },
                    { "X82", 'X', "Genital prolapse female" },
                    { "X83", 'X', "Vaginitis/vulvitis NOS" },
                    { "X84", 'X', "Cervicitis/endocervicitis" },
                    { "X85", 'X', "Cervical smear abnormal" },
                    { "X87", 'X', "Uterine polyp" },
                    { "X88", 'X', "Polycystic ovaries" },
                    { "X89", 'X', "Ovarian cyst" },
                    { "X99", 'X', "Female genital disease NOS" },
                    { "Y01", 'Y', "Pain in penis" },
                    { "Y02", 'Y', "Pain in testis/scrotum" },
                    { "Y03", 'Y', "Urethral discharge male" },
                    { "Y04", 'Y', "Genital symptom/complaint male NOS" },
                    { "Y05", 'Y', "Infertility/subfertility male" },
                    { "Y06", 'Y', "Sexual dysfunction male NOS" },
                    { "Y07", 'Y', "Sexual function concern male" },
                    { "Y08", 'Y', "Genital symptom male NOS" },
                    { "Y10", 'Y', "Infertility male NOS" },
                    { "Y13", 'Y', "Sterilisation male" },
                    { "Y14", 'Y', "Family planning male NOS" },
                    { "Y70", 'Y', "Syphilis male" },
                    { "Y71", 'Y', "Gonorrhoea male" },
                    { "Y72", 'Y', "Genital herpes male" },
                    { "Y73", 'Y', "Prostatitis/seminal vesiculitis" },
                    { "Y74", 'Y', "Orchitis/epididymitis" },
                    { "Y75", 'Y', "Balanitis" },
                    { "Y76", 'Y', "Condylomata acuminata male" },
                    { "Y77", 'Y', "Malignant neoplasm prostate" },
                    { "Y78", 'Y', "Malignant neoplasm male genital NOS" },
                    { "Y79", 'Y', "Benign neoplasm male genital" },
                    { "Y80", 'Y', "Congenital anomaly male genital" },
                    { "Y81", 'Y', "Phimosis/redundant prepuce" },
                    { "Y82", 'Y', "Hydrocele" },
                    { "Y83", 'Y', "Undescended testicle" },
                    { "Y84", 'Y', "Erectile dysfunction" },
                    { "Y85", 'Y', "Benign prostatic hypertrophy" },
                    { "Y99", 'Y', "Male genital disease NOS" },
                    { "Z01", 'Z', "Poverty/financial problem" },
                    { "Z02", 'Z', "Food/water problem" },
                    { "Z03", 'Z', "Housing/neighbourhood problem" },
                    { "Z04", 'Z', "Social cultural problem" },
                    { "Z05", 'Z', "Work problem" },
                    { "Z06", 'Z', "Unemployment problem" },
                    { "Z07", 'Z', "Education problem" },
                    { "Z08", 'Z', "Social welfare problem" },
                    { "Z09", 'Z', "Legal problem" },
                    { "Z10", 'Z', "Health care system problem" },
                    { "Z11", 'Z', "Compliance/being ill problem" },
                    { "Z12", 'Z', "Relationship problem with partner" },
                    { "Z13", 'Z', "Partner's behaviour problem" },
                    { "Z14", 'Z', "Illness problem partner" },
                    { "Z15", 'Z', "Loss/death problem partner" },
                    { "Z16", 'Z', "Relationship problem child" },
                    { "Z18", 'Z', "Illness problem child" },
                    { "Z19", 'Z', "Loss/death problem child" },
                    { "Z20", 'Z', "Relationship problem parent" },
                    { "Z21", 'Z', "Behaviour problem parent" },
                    { "Z22", 'Z', "Illness problem parent" },
                    { "Z23", 'Z', "Loss/death problem parent" },
                    { "Z24", 'Z', "Relationship problem sibling" },
                    { "Z25", 'Z', "Relationship problem family member NOS" },
                    { "Z27", 'Z', "Fear of social problem NOS" },
                    { "Z28", 'Z', "Limited function/disability NOS" },
                    { "Z29", 'Z', "Social problem NOS" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalFiles_EpisodeId",
                table: "MedicalFiles",
                column: "EpisodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Episodes_CreatedById",
                table: "Episodes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Episodes_HealthProblemId",
                table: "Episodes",
                column: "HealthProblemId");

            migrationBuilder.CreateIndex(
                name: "IX_Episodes_PatientId",
                table: "Episodes",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthProblems_IcpcCode",
                table: "HealthProblems",
                column: "IcpcCode");

            migrationBuilder.CreateIndex(
                name: "IX_HealthProblems_PatientId",
                table: "HealthProblems",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Soaps_EpisodeId",
                table: "Soaps",
                column: "EpisodeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalFiles_Episodes_EpisodeId",
                table: "MedicalFiles",
                column: "EpisodeId",
                principalTable: "Episodes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalFiles_Episodes_EpisodeId",
                table: "MedicalFiles");

            migrationBuilder.DropTable(
                name: "Soaps");

            migrationBuilder.DropTable(
                name: "Episodes");

            migrationBuilder.DropTable(
                name: "HealthProblems");

            migrationBuilder.DropTable(
                name: "HealthProfessionals");

            migrationBuilder.DropTable(
                name: "IcpcCodes");

            migrationBuilder.DropIndex(
                name: "IX_MedicalFiles_EpisodeId",
                table: "MedicalFiles");

            migrationBuilder.DropColumn(
                name: "EpisodeId",
                table: "MedicalFiles");
        }
    }
}
