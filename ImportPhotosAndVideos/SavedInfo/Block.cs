/*  SyncFolders aims to help you to synchronize two folders or drives, 
    e.g. keeping one as a backup with your family photos. Optionally, 
    some information for restoring of files can be added
 
    Copyright (C) 2024-2026 NataljaNeumann@gmx.de

    This program is free software; you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation; either version 2 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License along
    with this program; if not, write to the Free Software Foundation, Inc.,
    51 Franklin Street, Fifth Floor, Boston, MA 02110-1301 USA.
*/



using System;
using System.Collections.Generic;

namespace SyncFoldersApi
{
    //*******************************************************************************************************
    /// <summary>
    /// The implementation of a 4K block
    /// </summary>
    //*******************************************************************************************************
    [Serializable]
    public class Block : IEnumerable<byte>
    {
        //===================================================================================================
        /// <summary>
        /// The length of all the blocks
        /// </summary>
        const int s_nLength = 4096;

        //===================================================================================================
        /// <summary>
        /// The data of the block
        /// </summary>
        internal byte[] m_aData;


        //===================================================================================================
        /// <summary>
        /// Constructs a new block and inits it with zeros
        /// </summary>
        //===================================================================================================
        public Block()
        {
            // new array will init it with zeros
            m_aData = new byte[s_nLength];
        }



        //===================================================================================================
        /// <summary>
        /// Fillst the block starting from a particular position with zeros
        /// </summary>
        //===================================================================================================
        public void EraseFrom(int nPos)
        {
            byte by0 = 0;
            for (int i = nPos; i < m_aData.Length; i++)
                m_aData[i] = by0;
        }


        //===================================================================================================
        /// <summary>
        /// Gets the length of the block
        /// </summary>
        //===================================================================================================
        public int Length
        {
            get
            {
                return s_nLength;
            }
        }

 
        //===================================================================================================
        /// <summary>
        /// Bitwise XOR other block inside this block
        /// </summary>
        /// <param name="other">Other block</param>
        //===================================================================================================
        public void DoXor(Block other)
        {
            for (int i = m_aData.Length - 1; i >= 0; --i)
                m_aData[i] = (byte)(m_aData[i] ^ other.m_aData[i]);
        }



        //===================================================================================================
        /// <summary>
        /// Writes the block to stream
        /// </summary>
        /// <param name="s">Stream to write to</param>
        //===================================================================================================
        public void WriteTo(System.IO.Stream s)
        {
            s.Write(m_aData, 0, m_aData.Length);
        }


        //===================================================================================================
        /// <summary>
        /// Writes first part of the block to stream
        /// </summary>
        /// <param name="s">Stream to write to</param>
        /// <param name="nCount">Number of bytes to write</param>
        //===================================================================================================
        public void WriteFirstPartTo(System.IO.Stream s, int nCount)
        {
            s.Write(m_aData, 0, nCount);
        }


        //===================================================================================================
        /// <summary>
        /// Writes last part of the block to stream
        /// </summary>
        /// <param name="s">Stream to write to</param>
        /// <param name="nCount">Number of bytes to write</param>
        //===================================================================================================
        public void WriteLastPartTo(System.IO.Stream s, int nCount)
        {
            s.Write(m_aData, m_aData.Length-nCount, nCount);
        }

 
        //===================================================================================================
        /// <summary>
        /// Calculates hash code of the object
        /// </summary>
        /// <returns>hash code</returns>
        //===================================================================================================
        public override int GetHashCode()
        {
            int h = 0;
            for (int i = m_aData.Length; i >= 0; --i)
            {
                h = ((h << 1) | (h < 0 ? 1 : 0)) ^ (m_aData[i]);
            }
            return h;
        }


        #region IEnumerable<byte> Members

        //===================================================================================================
        /// <summary>
        /// Gets enumerator over contained bytes
        /// </summary>
        /// <returns>An enumerator object</returns>
        //===================================================================================================
        public IEnumerator<byte> GetEnumerator()
        {
            return ((IEnumerable<byte>)m_aData).GetEnumerator();
        }

        #endregion

        #region IEnumerable Members

        //===================================================================================================
        /// <summary>
        /// Gets enumerator over contained byte
        /// </summary>
        /// <returns>An enuerator over bytes as objects</returns>
        //===================================================================================================
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return m_aData.GetEnumerator();
        }

        #endregion


    }
}
