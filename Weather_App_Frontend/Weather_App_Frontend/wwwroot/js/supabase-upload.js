import { createClient } from "https://cdn.jsdelivr.net/npm/@supabase/supabase-js/+esm";

window.supabaseInterop = {
    uploadToSupabase: async (fileInputId, bucketName, path, supabaseUrl, supabaseKey) => {
        const input = document.getElementById(fileInputId);
        if (!input || input.files.length === 0) {
            return { success: false, message: "No file selected" };
        }

        const file = input.files[0];
        const supabase = createClient(supabaseUrl, supabaseKey);

        const { data, error } = await supabase.storage
            .from(bucketName)
            .upload(path, file, {
                cacheControl: '3600',
                upsert: true
            });

        if (error) {
            return { success: false, message: error.message };
        }

        const { data: publicData } = supabase.storage
            .from(bucketName)
            .getPublicUrl(path);

        return { success: true, url: publicData.publicUrl };
    },

    deleteFromSupabase: async (bucketName, path, supabaseUrl, supabaseKey) => {
        const supabase = createClient(supabaseUrl, supabaseKey);
        const { error } = await supabase.storage
            .from(bucketName)
            .remove([path]);

        if (error) {
            return { success: false, message: error.message };
        }

        return { success: true, message: "Deleted" };
    }
};
    