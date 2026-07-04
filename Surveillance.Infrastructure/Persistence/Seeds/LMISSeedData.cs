using Microsoft.EntityFrameworkCore;
using Surveillance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Surveillance.Infrastructure.Persistence.Seeds
{
    // =======================================================
    // LMIS MASTER DATA SEEDER
    // Covers:
    // - Diseases
    // - Symptoms
    // - Lab Tests
    // - Sample Types
    // - Disease ↔ Symptoms
    // - Disease ↔ LabTests
    // - LabTest ↔ SampleTypes
    //
    // Updated:
    // - Added Ebola Virus Disease with related symptoms/tests/samples
    // - Added selected high-value outbreak/notifiable diseases missing from master
    // =======================================================
    public static class LMISSeedData
    {
        public static void Seed(ModelBuilder builder)
        {
            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // ===================================================
            // SAMPLE TYPES
            // ===================================================
            builder.Entity<SampleType>().HasData(
                new SampleType { Id = 1, Name = "Blood" },
                new SampleType { Id = 2, Name = "Serum" },
                new SampleType { Id = 3, Name = "Urine" },
                new SampleType { Id = 4, Name = "Stool" },
                new SampleType { Id = 5, Name = "Swab" },
                new SampleType { Id = 6, Name = "CSF" },
                new SampleType { Id = 7, Name = "Sputum" },
                new SampleType { Id = 8, Name = "Skin Scraping" },
                new SampleType { Id = 9, Name = "Biopsy" },

                // Added for viral hemorrhagic fever / molecular diagnosis workflows
                new SampleType { Id = 10, Name = "EDTA Whole Blood" },
                new SampleType { Id = 11, Name = "Oral Swab" },
                new SampleType { Id = 12, Name = "Nasopharyngeal Swab" },
                new SampleType { Id = 13, Name = "Throat Swab" }
            );

            // ===================================================
            // SYMPTOMS
            // ===================================================
            builder.Entity<Symptom>().HasData(
                new Symptom { Id = 1, Name = "Fever" },
                new Symptom { Id = 2, Name = "Headache" },
                new Symptom { Id = 3, Name = "Rash" },
                new Symptom { Id = 4, Name = "Vomiting" },
                new Symptom { Id = 5, Name = "Diarrhea" },
                new Symptom { Id = 6, Name = "Cough" },
                new Symptom { Id = 7, Name = "Breathlessness" },
                new Symptom { Id = 8, Name = "Body Pain" },
                new Symptom { Id = 9, Name = "Joint Pain" },
                new Symptom { Id = 10, Name = "Bleeding" },
                new Symptom { Id = 11, Name = "Jaundice" },
                new Symptom { Id = 12, Name = "Abdominal Pain" },
                new Symptom { Id = 13, Name = "Neck Rigidity" },
                new Symptom { Id = 14, Name = "Seizure" },
                new Symptom { Id = 15, Name = "Paralysis" },
                new Symptom { Id = 16, Name = "Weight Loss" },
                new Symptom { Id = 17, Name = "Night Sweats" },
                new Symptom { Id = 18, Name = "Lymph Node Swelling" },
                new Symptom { Id = 19, Name = "Skin Lesions" },
                new Symptom { Id = 20, Name = "Sore Throat" },
                new Symptom { Id = 21, Name = "Conjunctivitis" },
                new Symptom { Id = 22, Name = "Fatigue" },
                new Symptom { Id = 23, Name = "Loss of Appetite" },
                new Symptom { Id = 24, Name = "Chills" },
                new Symptom { Id = 25, Name = "Chest Pain" },

                // Added
                new Symptom { Id = 26, Name = "Muscle Pain" },
                new Symptom { Id = 27, Name = "Weakness" },
                new Symptom { Id = 28, Name = "Unexplained Bleeding" },
                new Symptom { Id = 29, Name = "Red Eyes" },
                new Symptom { Id = 30, Name = "Difficulty Swallowing" },
                new Symptom { Id = 31, Name = "Runny Nose" },
                new Symptom { Id = 32, Name = "Parotid Swelling" },
                new Symptom { Id = 33, Name = "Pseudomembrane In Throat" },
                new Symptom { Id = 34, Name = "Whooping Cough" },
                new Symptom { Id = 35, Name = "Mouth Ulcers" },
                new Symptom { Id = 36, Name = "Hand Foot Rash" }
            );

            // ===================================================
            // LAB TESTS
            // ===================================================
            builder.Entity<LabTest>().HasData(
                new LabTest { Id = 1, Name = "CBC", ShortCode = "CBC", Description = "Complete Blood Count", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 2, Name = "Dengue NS1", ShortCode = "DNS1", Description = "Dengue NS1 Antigen Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 3, Name = "Dengue IgM", ShortCode = "DIGM", Description = "Dengue IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 4, Name = "Peripheral Smear", ShortCode = "PS", Description = "Peripheral Blood Smear", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 5, Name = "Malaria Antigen", ShortCode = "MAG", Description = "Malaria Rapid Antigen Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 6, Name = "RTPCR", ShortCode = "RTPCR", Description = "Real-Time PCR Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 7, Name = "Rapid Antigen Test", ShortCode = "RAT", Description = "Rapid Antigen Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 8, Name = "Widal Test", ShortCode = "WIDAL", Description = "Widal Test for Typhoid", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 9, Name = "Blood Culture", ShortCode = "BCULT", Description = "Blood Culture Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 72, CreatedAt = seedDate },
                new LabTest { Id = 10, Name = "Sputum AFB", ShortCode = "AFB", Description = "Sputum Acid Fast Bacilli Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 11, Name = "CBNAAT", ShortCode = "CBNAAT", Description = "Cartridge Based Nucleic Acid Amplification Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 12, Name = "CSF Analysis", ShortCode = "CSF", Description = "Cerebrospinal Fluid Analysis", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 13, Name = "ELISA", ShortCode = "ELISA", Description = "Enzyme-Linked Immunosorbent Assay", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 14, Name = "LFT", ShortCode = "LFT", Description = "Liver Function Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 15, Name = "KFT", ShortCode = "KFT", Description = "Kidney Function Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 16, Name = "Stool Culture", ShortCode = "SCULT", Description = "Stool Culture Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 72, CreatedAt = seedDate },
                new LabTest { Id = 17, Name = "Urine Routine", ShortCode = "URINE", Description = "Urine Routine Examination", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 18, Name = "Measles IgM", ShortCode = "MIGM", Description = "Measles IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 19, Name = "Rubella IgM", ShortCode = "RIGM", Description = "Rubella IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 20, Name = "HIV ELISA", ShortCode = "HIV", Description = "HIV ELISA Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 21, Name = "Hepatitis B Surface Antigen", ShortCode = "HBSAG", Description = "HBsAg Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 22, Name = "Hepatitis C Antibody", ShortCode = "HCV", Description = "HCV Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 23, Name = "Leptospira IgM", ShortCode = "LEPIGM", Description = "Leptospira IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 24, Name = "Scrub Typhus IgM", ShortCode = "STIGM", Description = "Scrub Typhus IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 25, Name = "JE IgM ELISA", ShortCode = "JEIGM", Description = "Japanese Encephalitis IgM ELISA", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },

                // Added for Ebola / VHF and missing notifiable disease workflows
                new LabTest { Id = 26, Name = "Ebola RT-PCR", ShortCode = "EBOVPCR", Description = "Ebola virus real-time reverse transcription PCR", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 27, Name = "Ebola Antigen Rapid Test", ShortCode = "EBOVRDT", Description = "Ebola virus antigen rapid diagnostic test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
                new LabTest { Id = 28, Name = "Ebola IgM ELISA", ShortCode = "EBOVIGM", Description = "Ebola virus IgM antibody ELISA", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 29, Name = "Ebola IgG ELISA", ShortCode = "EBOVIGG", Description = "Ebola virus IgG antibody ELISA", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 30, Name = "Marburg RT-PCR", ShortCode = "MARVPCR", Description = "Marburg virus real-time reverse transcription PCR", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 31, Name = "Zika RT-PCR", ShortCode = "ZIKAPCR", Description = "Zika virus real-time reverse transcription PCR", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 32, Name = "Zika IgM ELISA", ShortCode = "ZIKAIGM", Description = "Zika virus IgM antibody ELISA", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 33, Name = "Hepatitis A IgM", ShortCode = "HAVIGM", Description = "Hepatitis A IgM antibody test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 34, Name = "Hepatitis E IgM", ShortCode = "HEVIGM", Description = "Hepatitis E IgM antibody test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 35, Name = "Varicella IgM", ShortCode = "VZVIGM", Description = "Varicella zoster virus IgM antibody test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 36, Name = "Mumps IgM", ShortCode = "MUMPSIGM", Description = "Mumps IgM antibody test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 37, Name = "Throat Swab Culture", ShortCode = "THRCULT", Description = "Throat swab culture", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 72, CreatedAt = seedDate },
                new LabTest { Id = 38, Name = "Pertussis PCR", ShortCode = "PERTPCR", Description = "Bordetella pertussis PCR", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
                new LabTest { Id = 39, Name = "Polio Stool RT-PCR", ShortCode = "POLPCR", Description = "Poliovirus RT-PCR from stool sample", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 72, CreatedAt = seedDate },
                new LabTest { Id = 40, Name = "HFMD RT-PCR", ShortCode = "HFMDRTPCR", Description = "Enterovirus RT-PCR for hand, foot and mouth disease", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate }
            );

            // ===================================================
            // DISEASES
            // ===================================================
            builder.Entity<Disease>().HasData(
                new Disease { Id = 1, Name = "Dengue", IsNotifiable = true },
                new Disease { Id = 2, Name = "Malaria", IsNotifiable = true },
                new Disease { Id = 3, Name = "Chikungunya", IsNotifiable = true },
                new Disease { Id = 4, Name = "COVID-19", IsNotifiable = true },
                new Disease { Id = 5, Name = "Influenza", IsNotifiable = true },
                new Disease { Id = 6, Name = "Tuberculosis", IsNotifiable = true },
                new Disease { Id = 7, Name = "Typhoid", IsNotifiable = true },
                new Disease { Id = 8, Name = "Cholera", IsNotifiable = true },
                new Disease { Id = 9, Name = "Measles", IsNotifiable = true },
                new Disease { Id = 10, Name = "Rubella", IsNotifiable = true },
                new Disease { Id = 11, Name = "Meningitis", IsNotifiable = true },
                new Disease { Id = 12, Name = "AES/JE", IsNotifiable = true },
                new Disease { Id = 13, Name = "Hepatitis B", IsNotifiable = true },
                new Disease { Id = 14, Name = "Hepatitis C", IsNotifiable = true },
                new Disease { Id = 15, Name = "Leptospirosis", IsNotifiable = true },
                new Disease { Id = 16, Name = "Scrub Typhus", IsNotifiable = true },
                new Disease { Id = 17, Name = "Rabies", IsNotifiable = true },
                new Disease { Id = 18, Name = "Kala-azar", IsNotifiable = true },
                new Disease { Id = 19, Name = "Filariasis", IsNotifiable = true },
                new Disease { Id = 20, Name = "Leprosy", IsNotifiable = true },
                new Disease { Id = 21, Name = "HIV/AIDS", IsNotifiable = true },

                // Added
                new Disease { Id = 22, Name = "Ebola Virus Disease", IsNotifiable = true },
                new Disease { Id = 23, Name = "Marburg Virus Disease", IsNotifiable = true },
                new Disease { Id = 24, Name = "Zika Virus Disease", IsNotifiable = true },
                new Disease { Id = 25, Name = "Hepatitis A", IsNotifiable = true },
                new Disease { Id = 26, Name = "Hepatitis E", IsNotifiable = true },
                new Disease { Id = 27, Name = "Chickenpox", IsNotifiable = true },
                new Disease { Id = 28, Name = "Mumps", IsNotifiable = true },
                new Disease { Id = 29, Name = "Diphtheria", IsNotifiable = true },
                new Disease { Id = 30, Name = "Pertussis", IsNotifiable = true },
                new Disease { Id = 31, Name = "Polio", IsNotifiable = true },
                new Disease { Id = 32, Name = "Hand Foot and Mouth Disease", IsNotifiable = true }
            );

            // ===================================================
            // DISEASE ↔ SYMPTOM MAPPINGS
            // Weight: 10 = strongest clinical relevance
            // ===================================================
            builder.Entity<DiseaseSymptom>().HasData(
                // Dengue
                new DiseaseSymptom { DiseaseId = 1, SymptomId = 1, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 1, SymptomId = 2, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 1, SymptomId = 8, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 1, SymptomId = 10, Weight = 9 },

                // Malaria
                new DiseaseSymptom { DiseaseId = 2, SymptomId = 1, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 2, SymptomId = 24, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 2, SymptomId = 22, Weight = 7 },

                // Chikungunya
                new DiseaseSymptom { DiseaseId = 3, SymptomId = 1, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 3, SymptomId = 9, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 3, SymptomId = 3, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 3, SymptomId = 2, Weight = 5 },

                // COVID-19
                new DiseaseSymptom { DiseaseId = 4, SymptomId = 1, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 4, SymptomId = 6, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 4, SymptomId = 7, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 4, SymptomId = 22, Weight = 7 },

                // Influenza
                new DiseaseSymptom { DiseaseId = 5, SymptomId = 1, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 5, SymptomId = 6, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 5, SymptomId = 20, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 5, SymptomId = 8, Weight = 7 },

                // Tuberculosis
                new DiseaseSymptom { DiseaseId = 6, SymptomId = 6, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 6, SymptomId = 16, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 6, SymptomId = 17, Weight = 9 },

                // Typhoid
                new DiseaseSymptom { DiseaseId = 7, SymptomId = 1, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 7, SymptomId = 2, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 7, SymptomId = 12, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 7, SymptomId = 5, Weight = 6 },

                // Cholera
                new DiseaseSymptom { DiseaseId = 8, SymptomId = 5, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 8, SymptomId = 4, Weight = 8 },

                // Measles
                new DiseaseSymptom { DiseaseId = 9, SymptomId = 1, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 9, SymptomId = 3, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 9, SymptomId = 6, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 9, SymptomId = 21, Weight = 6 },

                // Rubella
                new DiseaseSymptom { DiseaseId = 10, SymptomId = 1, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 10, SymptomId = 3, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 10, SymptomId = 18, Weight = 7 },

                // Meningitis
                new DiseaseSymptom { DiseaseId = 11, SymptomId = 1, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 11, SymptomId = 2, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 11, SymptomId = 13, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 11, SymptomId = 14, Weight = 7 },

                // AES/JE
                new DiseaseSymptom { DiseaseId = 12, SymptomId = 1, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 12, SymptomId = 14, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 12, SymptomId = 13, Weight = 7 },

                // Hepatitis B
                new DiseaseSymptom { DiseaseId = 13, SymptomId = 11, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 13, SymptomId = 12, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 13, SymptomId = 22, Weight = 6 },

                // Hepatitis C
                new DiseaseSymptom { DiseaseId = 14, SymptomId = 11, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 14, SymptomId = 12, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 14, SymptomId = 22, Weight = 6 },

                // Leptospirosis
                new DiseaseSymptom { DiseaseId = 15, SymptomId = 1, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 15, SymptomId = 26, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 15, SymptomId = 21, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 15, SymptomId = 11, Weight = 7 },

                // Scrub Typhus
                new DiseaseSymptom { DiseaseId = 16, SymptomId = 1, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 16, SymptomId = 3, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 16, SymptomId = 18, Weight = 6 },

                // Rabies
                new DiseaseSymptom { DiseaseId = 17, SymptomId = 1, Weight = 5 },
                new DiseaseSymptom { DiseaseId = 17, SymptomId = 30, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 17, SymptomId = 14, Weight = 7 },

                // Kala-azar
                new DiseaseSymptom { DiseaseId = 18, SymptomId = 1, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 18, SymptomId = 16, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 18, SymptomId = 22, Weight = 7 },

                // Filariasis
                new DiseaseSymptom { DiseaseId = 19, SymptomId = 1, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 19, SymptomId = 18, Weight = 6 },

                // Leprosy
                new DiseaseSymptom { DiseaseId = 20, SymptomId = 19, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 20, SymptomId = 15, Weight = 5 },

                // HIV/AIDS
                new DiseaseSymptom { DiseaseId = 21, SymptomId = 1, Weight = 5 },
                new DiseaseSymptom { DiseaseId = 21, SymptomId = 16, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 21, SymptomId = 18, Weight = 7 },

                // Ebola Virus Disease
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 1, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 2, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 22, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 27, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 26, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 4, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 5, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 12, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 23, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 28, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 29, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 22, SymptomId = 20, Weight = 5 },

                // Marburg Virus Disease
                new DiseaseSymptom { DiseaseId = 23, SymptomId = 1, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 23, SymptomId = 2, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 23, SymptomId = 26, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 23, SymptomId = 4, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 23, SymptomId = 5, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 23, SymptomId = 28, Weight = 10 },

                // Zika Virus Disease
                new DiseaseSymptom { DiseaseId = 24, SymptomId = 1, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 24, SymptomId = 3, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 24, SymptomId = 9, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 24, SymptomId = 21, Weight = 8 },

                // Hepatitis A
                new DiseaseSymptom { DiseaseId = 25, SymptomId = 1, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 25, SymptomId = 11, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 25, SymptomId = 12, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 25, SymptomId = 4, Weight = 6 },

                // Hepatitis E
                new DiseaseSymptom { DiseaseId = 26, SymptomId = 1, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 26, SymptomId = 11, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 26, SymptomId = 12, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 26, SymptomId = 4, Weight = 6 },

                // Chickenpox
                new DiseaseSymptom { DiseaseId = 27, SymptomId = 1, Weight = 7 },
                new DiseaseSymptom { DiseaseId = 27, SymptomId = 3, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 27, SymptomId = 19, Weight = 9 },

                // Mumps
                new DiseaseSymptom { DiseaseId = 28, SymptomId = 1, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 28, SymptomId = 2, Weight = 5 },
                new DiseaseSymptom { DiseaseId = 28, SymptomId = 32, Weight = 10 },

                // Diphtheria
                new DiseaseSymptom { DiseaseId = 29, SymptomId = 1, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 29, SymptomId = 20, Weight = 8 },
                new DiseaseSymptom { DiseaseId = 29, SymptomId = 33, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 29, SymptomId = 30, Weight = 6 },

                // Pertussis
                new DiseaseSymptom { DiseaseId = 30, SymptomId = 6, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 30, SymptomId = 34, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 30, SymptomId = 4, Weight = 5 },

                // Polio
                new DiseaseSymptom { DiseaseId = 31, SymptomId = 1, Weight = 5 },
                new DiseaseSymptom { DiseaseId = 31, SymptomId = 15, Weight = 10 },
                new DiseaseSymptom { DiseaseId = 31, SymptomId = 13, Weight = 6 },

                // Hand Foot and Mouth Disease
                new DiseaseSymptom { DiseaseId = 32, SymptomId = 1, Weight = 6 },
                new DiseaseSymptom { DiseaseId = 32, SymptomId = 35, Weight = 9 },
                new DiseaseSymptom { DiseaseId = 32, SymptomId = 36, Weight = 10 }
            );

            // ===================================================
            // DISEASE ↔ LAB TEST MAPPINGS
            // ===================================================
            builder.Entity<DiseaseLabTest>().HasData(
                // Dengue
                new DiseaseLabTest { DiseaseId = 1, LabTestId = 1 },
                new DiseaseLabTest { DiseaseId = 1, LabTestId = 2 },
                new DiseaseLabTest { DiseaseId = 1, LabTestId = 3 },

                // Malaria
                new DiseaseLabTest { DiseaseId = 2, LabTestId = 4 },
                new DiseaseLabTest { DiseaseId = 2, LabTestId = 5 },
                new DiseaseLabTest { DiseaseId = 2, LabTestId = 1 },

                // Chikungunya
                new DiseaseLabTest { DiseaseId = 3, LabTestId = 6 },
                new DiseaseLabTest { DiseaseId = 3, LabTestId = 13 },

                // COVID-19
                new DiseaseLabTest { DiseaseId = 4, LabTestId = 6 },
                new DiseaseLabTest { DiseaseId = 4, LabTestId = 7 },

                // Influenza
                new DiseaseLabTest { DiseaseId = 5, LabTestId = 6 },
                new DiseaseLabTest { DiseaseId = 5, LabTestId = 7 },

                // Tuberculosis
                new DiseaseLabTest { DiseaseId = 6, LabTestId = 10 },
                new DiseaseLabTest { DiseaseId = 6, LabTestId = 11 },

                // Typhoid
                new DiseaseLabTest { DiseaseId = 7, LabTestId = 8 },
                new DiseaseLabTest { DiseaseId = 7, LabTestId = 9 },

                // Cholera
                new DiseaseLabTest { DiseaseId = 8, LabTestId = 16 },

                // Measles
                new DiseaseLabTest { DiseaseId = 9, LabTestId = 18 },

                // Rubella
                new DiseaseLabTest { DiseaseId = 10, LabTestId = 19 },

                // Meningitis
                new DiseaseLabTest { DiseaseId = 11, LabTestId = 12 },
                new DiseaseLabTest { DiseaseId = 11, LabTestId = 9 },

                // AES/JE
                new DiseaseLabTest { DiseaseId = 12, LabTestId = 25 },
                new DiseaseLabTest { DiseaseId = 12, LabTestId = 12 },

                // Hepatitis B/C
                new DiseaseLabTest { DiseaseId = 13, LabTestId = 21 },
                new DiseaseLabTest { DiseaseId = 14, LabTestId = 22 },

                // Leptospirosis / Scrub Typhus
                new DiseaseLabTest { DiseaseId = 15, LabTestId = 23 },
                new DiseaseLabTest { DiseaseId = 16, LabTestId = 24 },

                // HIV
                new DiseaseLabTest { DiseaseId = 21, LabTestId = 20 },

                // Ebola Virus Disease
                new DiseaseLabTest { DiseaseId = 22, LabTestId = 1 },
                new DiseaseLabTest { DiseaseId = 22, LabTestId = 14 },
                new DiseaseLabTest { DiseaseId = 22, LabTestId = 15 },
                new DiseaseLabTest { DiseaseId = 22, LabTestId = 26 },
                new DiseaseLabTest { DiseaseId = 22, LabTestId = 27 },
                new DiseaseLabTest { DiseaseId = 22, LabTestId = 28 },
                new DiseaseLabTest { DiseaseId = 22, LabTestId = 29 },

                // Marburg Virus Disease
                new DiseaseLabTest { DiseaseId = 23, LabTestId = 1 },
                new DiseaseLabTest { DiseaseId = 23, LabTestId = 14 },
                new DiseaseLabTest { DiseaseId = 23, LabTestId = 15 },
                new DiseaseLabTest { DiseaseId = 23, LabTestId = 30 },

                // Zika Virus Disease
                new DiseaseLabTest { DiseaseId = 24, LabTestId = 31 },
                new DiseaseLabTest { DiseaseId = 24, LabTestId = 32 },

                // Hepatitis A/E
                new DiseaseLabTest { DiseaseId = 25, LabTestId = 33 },
                new DiseaseLabTest { DiseaseId = 25, LabTestId = 14 },
                new DiseaseLabTest { DiseaseId = 26, LabTestId = 34 },
                new DiseaseLabTest { DiseaseId = 26, LabTestId = 14 },

                // Chickenpox / Mumps
                new DiseaseLabTest { DiseaseId = 27, LabTestId = 35 },
                new DiseaseLabTest { DiseaseId = 28, LabTestId = 36 },

                // Diphtheria / Pertussis / Polio / HFMD
                new DiseaseLabTest { DiseaseId = 29, LabTestId = 37 },
                new DiseaseLabTest { DiseaseId = 30, LabTestId = 38 },
                new DiseaseLabTest { DiseaseId = 31, LabTestId = 39 },
                new DiseaseLabTest { DiseaseId = 32, LabTestId = 40 }
            );

            // ===================================================
            // LAB TEST ↔ SAMPLE TYPE MAPPINGS
            // ===================================================
            builder.Entity<LabTestSampleType>().HasData(
                new LabTestSampleType { LabTestId = 1, SampleTypeId = 1 },
                new LabTestSampleType { LabTestId = 2, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 3, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 4, SampleTypeId = 1 },
                new LabTestSampleType { LabTestId = 5, SampleTypeId = 1 },
                new LabTestSampleType { LabTestId = 6, SampleTypeId = 5 },
                new LabTestSampleType { LabTestId = 7, SampleTypeId = 5 },
                new LabTestSampleType { LabTestId = 8, SampleTypeId = 1 },
                new LabTestSampleType { LabTestId = 9, SampleTypeId = 1 },
                new LabTestSampleType { LabTestId = 10, SampleTypeId = 7 },
                new LabTestSampleType { LabTestId = 11, SampleTypeId = 7 },
                new LabTestSampleType { LabTestId = 12, SampleTypeId = 6 },
                new LabTestSampleType { LabTestId = 13, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 14, SampleTypeId = 1 },
                new LabTestSampleType { LabTestId = 15, SampleTypeId = 1 },
                new LabTestSampleType { LabTestId = 16, SampleTypeId = 4 },
                new LabTestSampleType { LabTestId = 17, SampleTypeId = 3 },
                new LabTestSampleType { LabTestId = 18, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 19, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 20, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 21, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 22, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 23, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 24, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 25, SampleTypeId = 2 },

                // Added test/sample mappings
                new LabTestSampleType { LabTestId = 26, SampleTypeId = 10 }, // Ebola RT-PCR: EDTA whole blood preferred
                new LabTestSampleType { LabTestId = 26, SampleTypeId = 11 }, // Ebola RT-PCR: oral swab when blood unavailable / special context
                new LabTestSampleType { LabTestId = 27, SampleTypeId = 10 },
                new LabTestSampleType { LabTestId = 28, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 29, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 30, SampleTypeId = 10 },
                new LabTestSampleType { LabTestId = 30, SampleTypeId = 11 },
                new LabTestSampleType { LabTestId = 31, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 31, SampleTypeId = 3 },
                new LabTestSampleType { LabTestId = 32, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 33, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 34, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 35, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 36, SampleTypeId = 2 },
                new LabTestSampleType { LabTestId = 37, SampleTypeId = 13 },
                new LabTestSampleType { LabTestId = 38, SampleTypeId = 12 },
                new LabTestSampleType { LabTestId = 39, SampleTypeId = 4 },
                new LabTestSampleType { LabTestId = 40, SampleTypeId = 13 },
                new LabTestSampleType { LabTestId = 40, SampleTypeId = 5 }
            );
        }
    }
}


































//namespace Surveillance.Infrastructure.Persistence.Seeds
//{


//// =======================================================
//// LMIS MASTER DATA SEEDER
//// Covers:
//// - Diseases
//// - Symptoms
//// - Lab Tests
//// - Sample Types
//// - Disease ↔ Symptoms
//// - Disease ↔ LabTests
//// - LabTest ↔ SampleTypes
//// =======================================================

//using Surveillance.Domain.Entities;


//    public static class LMISSeedData
//    {
//        public static void Seed(ModelBuilder builder)
//        {
//            // ===================================================
//            // SAMPLE TYPES
//            // ===================================================


//            builder.Entity<SampleType>().HasData(

//                new SampleType { Id = 1, Name = "Blood" },
//                new SampleType { Id = 2, Name = "Serum" },
//                new SampleType { Id = 3, Name = "Urine" },
//                new SampleType { Id = 4, Name = "Stool" },
//                new SampleType { Id = 5, Name = "Swab" },
//                new SampleType { Id = 6, Name = "CSF" },
//                new SampleType { Id = 7, Name = "Sputum" },
//                new SampleType { Id = 8, Name = "Skin Scraping" },
//                new SampleType { Id = 9, Name = "Biopsy" }
//            );

//            // ===================================================
//            // SYMPTOMS
//            // ===================================================

//            builder.Entity<Symptom>().HasData(

//                new Symptom { Id = 1, Name = "Fever" },
//                new Symptom { Id = 2, Name = "Headache" },
//                new Symptom { Id = 3, Name = "Rash" },
//                new Symptom { Id = 4, Name = "Vomiting" },
//                new Symptom { Id = 5, Name = "Diarrhea" },
//                new Symptom { Id = 6, Name = "Cough" },
//                new Symptom { Id = 7, Name = "Breathlessness" },
//                new Symptom { Id = 8, Name = "Body Pain" },
//                new Symptom { Id = 9, Name = "Joint Pain" },
//                new Symptom { Id = 10, Name = "Bleeding" },
//                new Symptom { Id = 11, Name = "Jaundice" },
//                new Symptom { Id = 12, Name = "Abdominal Pain" },
//                new Symptom { Id = 13, Name = "Neck Rigidity" },
//                new Symptom { Id = 14, Name = "Seizure" },
//                new Symptom { Id = 15, Name = "Paralysis" },
//                new Symptom { Id = 16, Name = "Weight Loss" },
//                new Symptom { Id = 17, Name = "Night Sweats" },
//                new Symptom { Id = 18, Name = "Lymph Node Swelling" },
//                new Symptom { Id = 19, Name = "Skin Lesions" },
//                new Symptom { Id = 20, Name = "Sore Throat" },
//                new Symptom { Id = 21, Name = "Conjunctivitis" },
//                new Symptom { Id = 22, Name = "Fatigue" },
//                new Symptom { Id = 23, Name = "Loss of Appetite" },
//                new Symptom { Id = 24, Name = "Chills" },
//                new Symptom { Id = 25, Name = "Chest Pain" }
//            );

//            // ===================================================
//            // LAB TESTS
//            // ===================================================

//            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

//            builder.Entity<LabTest>().HasData(
//                new LabTest { Id = 1, Name = "CBC", ShortCode = "CBC", Description = "Complete Blood Count", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 2, Name = "Dengue NS1", ShortCode = "DNS1", Description = "Dengue NS1 Antigen Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 3, Name = "Dengue IgM", ShortCode = "DIGM", Description = "Dengue IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 4, Name = "Peripheral Smear", ShortCode = "PS", Description = "Peripheral Blood Smear", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 5, Name = "Malaria Antigen", ShortCode = "MAG", Description = "Malaria Rapid Antigen Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 6, Name = "RTPCR", ShortCode = "RTPCR", Description = "Real-Time PCR Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 7, Name = "Rapid Antigen Test", ShortCode = "RAT", Description = "Rapid Antigen Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 8, Name = "Widal Test", ShortCode = "WIDAL", Description = "Widal Test for Typhoid", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 9, Name = "Blood Culture", ShortCode = "BCULT", Description = "Blood Culture Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 72, CreatedAt = seedDate },
//                new LabTest { Id = 10, Name = "Sputum AFB", ShortCode = "AFB", Description = "Sputum Acid Fast Bacilli Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 11, Name = "CBNAAT", ShortCode = "CBNAAT", Description = "Cartridge Based Nucleic Acid Amplification Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 12, Name = "CSF Analysis", ShortCode = "CSF", Description = "Cerebrospinal Fluid Analysis", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 13, Name = "ELISA", ShortCode = "ELISA", Description = "Enzyme-Linked Immunosorbent Assay", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 14, Name = "LFT", ShortCode = "LFT", Description = "Liver Function Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 15, Name = "KFT", ShortCode = "KFT", Description = "Kidney Function Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 16, Name = "Stool Culture", ShortCode = "SCULT", Description = "Stool Culture Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 72, CreatedAt = seedDate },
//                new LabTest { Id = 17, Name = "Urine Routine", ShortCode = "URINE", Description = "Urine Routine Examination", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 24, CreatedAt = seedDate },
//                new LabTest { Id = 18, Name = "Measles IgM", ShortCode = "MIGM", Description = "Measles IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 19, Name = "Rubella IgM", ShortCode = "RIGM", Description = "Rubella IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 20, Name = "HIV ELISA", ShortCode = "HIV", Description = "HIV ELISA Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 21, Name = "Hepatitis B Surface Antigen", ShortCode = "HBSAG", Description = "HBsAg Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 22, Name = "Hepatitis C Antibody", ShortCode = "HCV", Description = "HCV Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 23, Name = "Leptospira IgM", ShortCode = "LEPIGM", Description = "Leptospira IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 24, Name = "Scrub Typhus IgM", ShortCode = "STIGM", Description = "Scrub Typhus IgM Antibody Test", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate },
//                new LabTest { Id = 25, Name = "JE IgM ELISA", ShortCode = "JEIGM", Description = "Japanese Encephalitis IgM ELISA", IsActive = true, RequiresVerification = true, ExpectedTurnaroundHours = 48, CreatedAt = seedDate }
//            );

//            // ===================================================
//            // DISEASES
//            // ===================================================

//            builder.Entity<Disease>().HasData(

//                new Disease { Id = 1, Name = "Dengue", IsNotifiable = true },
//                new Disease { Id = 2, Name = "Malaria", IsNotifiable = true },
//                new Disease { Id = 3, Name = "Chikungunya", IsNotifiable = true },
//                new Disease { Id = 4, Name = "COVID-19", IsNotifiable = true },
//                new Disease { Id = 5, Name = "Influenza", IsNotifiable = true },
//                new Disease { Id = 6, Name = "Tuberculosis", IsNotifiable = true },
//                new Disease { Id = 7, Name = "Typhoid", IsNotifiable = true },
//                new Disease { Id = 8, Name = "Cholera", IsNotifiable = true },
//                new Disease { Id = 9, Name = "Measles", IsNotifiable = true },
//                new Disease { Id = 10, Name = "Rubella", IsNotifiable = true },
//                new Disease { Id = 11, Name = "Meningitis", IsNotifiable = true },
//                new Disease { Id = 12, Name = "AES/JE", IsNotifiable = true },
//                new Disease { Id = 13, Name = "Hepatitis B", IsNotifiable = true },
//                new Disease { Id = 14, Name = "Hepatitis C", IsNotifiable = true },
//                new Disease { Id = 15, Name = "Leptospirosis", IsNotifiable = true },
//                new Disease { Id = 16, Name = "Scrub Typhus", IsNotifiable = true },
//                new Disease { Id = 17, Name = "Rabies", IsNotifiable = true },
//                new Disease { Id = 18, Name = "Kala-azar", IsNotifiable = true },
//                new Disease { Id = 19, Name = "Filariasis", IsNotifiable = true },
//                new Disease { Id = 20, Name = "Leprosy", IsNotifiable = true },
//                new Disease { Id = 21, Name = "HIV/AIDS", IsNotifiable = true }
//            );

//            // ===================================================
//            // DISEASE ↔ SYMPTOM MAPPINGS
//            // ===================================================

//            builder.Entity<DiseaseSymptom>().HasData(

//                // Dengue
//                new DiseaseSymptom { DiseaseId = 1, SymptomId = 1, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 1, SymptomId = 2, Weight = 8 },
//                new DiseaseSymptom { DiseaseId = 1, SymptomId = 8, Weight = 8 },
//                new DiseaseSymptom { DiseaseId = 1, SymptomId = 10, Weight = 9 },

//                // Malaria
//                new DiseaseSymptom { DiseaseId = 2, SymptomId = 1, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 2, SymptomId = 24, Weight = 9 },
//                new DiseaseSymptom { DiseaseId = 2, SymptomId = 22, Weight = 7 },

//                // COVID
//                new DiseaseSymptom { DiseaseId = 4, SymptomId = 1, Weight = 8 },
//                new DiseaseSymptom { DiseaseId = 4, SymptomId = 6, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 4, SymptomId = 7, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 4, SymptomId = 22, Weight = 7 },

//                // TB
//                new DiseaseSymptom { DiseaseId = 6, SymptomId = 6, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 6, SymptomId = 16, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 6, SymptomId = 17, Weight = 9 },

//                // Cholera
//                new DiseaseSymptom { DiseaseId = 8, SymptomId = 5, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 8, SymptomId = 4, Weight = 8 },

//                // Measles
//                new DiseaseSymptom { DiseaseId = 9, SymptomId = 1, Weight = 7 },
//                new DiseaseSymptom { DiseaseId = 9, SymptomId = 3, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 9, SymptomId = 6, Weight = 7 },

//                // Hepatitis B
//                new DiseaseSymptom { DiseaseId = 13, SymptomId = 11, Weight = 10 },
//                new DiseaseSymptom { DiseaseId = 13, SymptomId = 12, Weight = 7 },
//                new DiseaseSymptom { DiseaseId = 13, SymptomId = 22, Weight = 6 }
//            );

//            // ===================================================
//            // DISEASE ↔ LAB TEST MAPPINGS
//            // ===================================================

//            builder.Entity<DiseaseLabTest>().HasData(

//                // Dengue
//                new DiseaseLabTest { DiseaseId = 1, LabTestId = 1 },
//                new DiseaseLabTest { DiseaseId = 1, LabTestId = 2 },
//                new DiseaseLabTest { DiseaseId = 1, LabTestId = 3 },

//                // Malaria
//                new DiseaseLabTest { DiseaseId = 2, LabTestId = 4 },
//                new DiseaseLabTest { DiseaseId = 2, LabTestId = 5 },
//                new DiseaseLabTest { DiseaseId = 2, LabTestId = 1 },

//                // COVID
//                new DiseaseLabTest { DiseaseId = 4, LabTestId = 6 },
//                new DiseaseLabTest { DiseaseId = 4, LabTestId = 7 },

//                // TB
//                new DiseaseLabTest { DiseaseId = 6, LabTestId = 10 },
//                new DiseaseLabTest { DiseaseId = 6, LabTestId = 11 },

//                // Typhoid
//                new DiseaseLabTest { DiseaseId = 7, LabTestId = 8 },
//                new DiseaseLabTest { DiseaseId = 7, LabTestId = 9 },

//                // Cholera
//                new DiseaseLabTest { DiseaseId = 8, LabTestId = 16 },

//                // Measles
//                new DiseaseLabTest { DiseaseId = 9, LabTestId = 18 },

//                // Rubella
//                new DiseaseLabTest { DiseaseId = 10, LabTestId = 19 },

//                // HIV
//                new DiseaseLabTest { DiseaseId = 21, LabTestId = 20 }
//            );

//            // ===================================================
//            // LAB TEST ↔ SAMPLE TYPE MAPPINGS
//            // ===================================================

//            builder.Entity<LabTestSampleType>().HasData(

//                new LabTestSampleType { LabTestId = 1, SampleTypeId = 1 },
//                new LabTestSampleType { LabTestId = 2, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 3, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 4, SampleTypeId = 1 },
//                new LabTestSampleType { LabTestId = 5, SampleTypeId = 1 },
//                new LabTestSampleType { LabTestId = 6, SampleTypeId = 5 },
//                new LabTestSampleType { LabTestId = 7, SampleTypeId = 5 },
//                new LabTestSampleType { LabTestId = 8, SampleTypeId = 1 },
//                new LabTestSampleType { LabTestId = 9, SampleTypeId = 1 },
//                new LabTestSampleType { LabTestId = 10, SampleTypeId = 7 },
//                new LabTestSampleType { LabTestId = 11, SampleTypeId = 7 },
//                new LabTestSampleType { LabTestId = 12, SampleTypeId = 6 },
//                new LabTestSampleType { LabTestId = 13, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 14, SampleTypeId = 1 },
//                new LabTestSampleType { LabTestId = 15, SampleTypeId = 1 },
//                new LabTestSampleType { LabTestId = 16, SampleTypeId = 4 },
//                new LabTestSampleType { LabTestId = 17, SampleTypeId = 3 },
//                new LabTestSampleType { LabTestId = 18, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 19, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 20, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 21, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 22, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 23, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 24, SampleTypeId = 2 },
//                new LabTestSampleType { LabTestId = 25, SampleTypeId = 2 }
//            );
//        }
//    }

//}
