'use client';
import React, { useState, useRef } from 'react';
import axios from 'axios';
import { toast } from 'react-hot-toast';

interface FileUploadProps {
  onUploadSuccess: (url: string) => void;
  accept?: string;
  maxSizeMB?: number;
}

export default function FileUpload({ onUploadSuccess, accept = "*", maxSizeMB = 10 }: FileUploadProps) {
  const [isDragging, setIsDragging] = useState(false);
  const [isUploading, setIsUploading] = useState(false);
  const fileInputRef = useRef<HTMLInputElement>(null);

  const handleUpload = async (file: File) => {
    if (file.size > maxSizeMB * 1024 * 1024) {
      toast.error(`File quá lớn! Tối đa ${maxSizeMB}MB.`);
      return;
    }

    const formData = new FormData();
    formData.append('file', file);

    try {
      setIsUploading(true);
      const apiUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:8080';
      const token = localStorage.getItem('access_token');
      
      const res = await axios.post(`${apiUrl}/api/v1/uploads`, formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
          Authorization: `Bearer ${token}`
        }
      });
      
      toast.success('Upload thành công!');
      onUploadSuccess(`${apiUrl}${res.data.url}`);
    } catch (err: any) {
      console.error(err);
      toast.error(err.response?.data?.message || 'Lỗi khi upload file.');
    } finally {
      setIsUploading(false);
    }
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setIsDragging(false);
    if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
      handleUpload(e.dataTransfer.files[0]);
    }
  };

  return (
    <div
      className={`file-upload-zone ${isDragging ? 'dragging' : ''} ${isUploading ? 'uploading' : ''}`}
      onDragOver={(e) => { e.preventDefault(); setIsDragging(true); }}
      onDragLeave={() => setIsDragging(false)}
      onDrop={handleDrop}
      onClick={() => fileInputRef.current?.click()}
      style={{
        border: '2px dashed var(--border)',
        borderRadius: 8,
        padding: '24px',
        textAlign: 'center',
        cursor: 'pointer',
        background: isDragging ? 'hsl(var(--accent-hsl) / 0.1)' : 'transparent',
        transition: 'all 0.2s',
        color: 'var(--text-muted)'
      }}
    >
      <input
        type="file"
        ref={fileInputRef}
        style={{ display: 'none' }}
        accept={accept}
        onChange={(e) => e.target.files && handleUpload(e.target.files[0])}
      />
      {isUploading ? (
        <span>Đang tải lên...</span>
      ) : (
        <span>
          <strong>Kéo thả file vào đây</strong> hoặc click để chọn file.<br />
          <small>Hỗ trợ: {accept} (Tối đa {maxSizeMB}MB)</small>
        </span>
      )}
    </div>
  );
}
