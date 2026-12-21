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
    /// Objects of this class provide means for analyzing and saving information
    /// about a file, as well as possibility to restore some of the missing parts.
    /// 
    /// The restore algorithm works as XOR of blocks. E.g. if there are 16 blocks
    /// (64K) stored in m_aBlocks then a continuous error range of 64K can be restored.
    /// Additionally, if only one block in a range is bad, then there is a good
    /// probability that two or three ranges, consisting of 1 block each, can be 
    /// restored.
    /// 
    /// But, if two blocks (e.g. block 0 of the original file and block 32 of the
    /// original file) hit the same XORed lBlockIndex 0 in m_aBlocks (since 0%16 = 0 = 32%16)
    /// then neither of the blocks can be restored. We need to XOR all but one block
    /// for each lBlockIndex in m_aBlocks, so the remaining data reads exactly the missing
    /// block.
    /// 
    /// Having two rows of blocks with different lengths improves the probability
    /// of restoring single block failures (e.g. if length of m_aBlocks is 16 and
    /// length of m_aOtherBlocks is 17 then non-restorable single blocks will be
    /// every 16*17 = 272 blocks, not every 16+17=33 blocks) but it reduces the
    /// maximum number of blocks that can be restored in a continuous range by half.
    /// </summary>
    //*******************************************************************************************************

    public class SavedInfo
    {

        /// <summary>
        /// Holds the file length of the original file
        /// </summary>
        long m_lFileLength;
        /// <summary>
        /// Holds the time stamp of the original file
        /// </summary>
        DateTime m_dtmFileTimestampUtc;
        /// <summary>
        /// Holds first row of blocks for restoring single block failures
        /// </summary>
        public List<Block?> m_aBlocks = new List<Block?>();
        /// <summary>
        /// Holds second row of blocks for restoring single block failures
        /// </summary>
        public List<Block?> m_aOtherBlocks = new List<Block?>();
        /// <summary>
        /// Simple checksums of the blocks of the original file
        /// </summary>
        List<byte[]> m_aChecksums = new List<byte[]>();
        //===================================================================================================
        /// <summary>
        /// List of found primes
        /// </summary>
        static List<int> s_oFoundPrimes = new List<int>(1000);


        //===================================================================================================
        /// <summary>
        /// Gets the length of the original file
        /// </summary>
        //===================================================================================================
        public long Length
        {
            get
            {
                return m_lFileLength;
            }
        }




        //===================================================================================================
        /// <summary>
        /// Constructs a new SavedInfo with data
        /// </summary>
        /// <param name="lFileLength">The length of the file</param>
        /// <param name="dtmFileTimestampUtc">The UTC timestamp of the file</param>
        /// <param name="bForceOtherBlocks">Force creation of second row of blocks, even if
        /// the file is too small for it</param>
        //===================================================================================================
        public SavedInfo(
            long lFileLength, 
            DateTime dtmFileTimestampUtc, 
            bool bForceOtherBlocks)
        {
            m_lFileLength = lFileLength;
            m_dtmFileTimestampUtc = dtmFileTimestampUtc;

            Block oTestBlock = new Block();

            // maxblocks is at least 0.5 per cent of the file or at least 64K in 64K steps
            int nMaxBlocks = ((int)(lFileLength / 200) / (1024 * 64) * (1024 * 64) / oTestBlock.Length);

            if (nMaxBlocks < 1024 * 64 / oTestBlock.Length)
                nMaxBlocks = 1024 * 64 / oTestBlock.Length;

            // no more blocks than half original file, if the file is small
            if (nMaxBlocks > (lFileLength + oTestBlock.Length - 1) / oTestBlock.Length / 2)
            {
                // standard: half the size of the original file for small files
                nMaxBlocks = Math.Max(1, (int)((lFileLength + oTestBlock.Length - 1) / oTestBlock.Length / 2));
            }


            // if file empty then no blocks
            if (lFileLength == 0)
            {
                // init checksums
                m_aChecksums = new List<byte[]>();
                return;
            }


            // calculate the length of the second row: Total number of blocks ~ 1% in
            // both rows
            int nMaxOtherBlocks = (int)(lFileLength / 100
                / oTestBlock.Length - nMaxBlocks);


            // if there are really many blocks
            if (nMaxBlocks > 16 && (nMaxBlocks * (long)nMaxBlocks) > lFileLength / oTestBlock.Length)
            {
                nMaxBlocks = (int)Math.Round(Math.Sqrt(lFileLength / oTestBlock.Length));
                nMaxBlocks = FindNextPrime(nMaxBlocks);
                nMaxOtherBlocks = FindNextPrime(nMaxBlocks + (1024 * 64) / oTestBlock.Length);

                // fill first row of the blocks
                for (int i = nMaxBlocks - 1; i >= 0; --i)
                    m_aBlocks.Add(new Block());

                // fill second row of blocks
                for (int i = nMaxOtherBlocks - 1; i >= 0; --i)
                    m_aOtherBlocks.Add(new Block());

                // init checksums
                m_aChecksums = new List<byte[]>();

                return;
            }

            // fill first row of the blocks
            for (int i = nMaxBlocks - 1; i >= 0; --i)
                m_aBlocks.Add(new Block());


            // if the original file is too small for two rows then no second row
            if ( (nMaxOtherBlocks <  3) && !bForceOtherBlocks)
                nMaxOtherBlocks = 0;
            else
            {
                // make the second number of blocks odd
                if ((nMaxOtherBlocks & 1) == 0)
                {
                    nMaxOtherBlocks--;
                }

                // if there are many blocks
                if (nMaxBlocks >= 48)
                {
                    // default: one block more
                    nMaxOtherBlocks = nMaxBlocks + 1;

                    // try to find a length of at least 17 blocks
                    // so there is a chance for restoring two different 16K ranges
                    for (int i = 17; i * 2 < nMaxBlocks; i += 2)
                    {
                        if ((nMaxBlocks % i) != 0)
                        {
                            nMaxOtherBlocks = nMaxBlocks - i;
                            break;
                        }
                    }
                } else if (bForceOtherBlocks && nMaxOtherBlocks< (1024 * 64) / oTestBlock.Length)
                {
                    // same procedure for 32K
                    if (nMaxBlocks >= 24 && ((nMaxBlocks % 9) != 0))
                        nMaxOtherBlocks = nMaxBlocks - 9;
                    else if (nMaxBlocks >= 12 && ((nMaxBlocks % 5) != 0))
                        nMaxOtherBlocks = nMaxBlocks - 5;
                    else if (nMaxBlocks >= 6 && ((nMaxBlocks % 3) != 0))
                        nMaxOtherBlocks = nMaxBlocks - 3;
                    else
                        // default: one block more
                        nMaxOtherBlocks = nMaxBlocks + 1;
                }
            }

            // fill second row of blocks
            for (int i = nMaxOtherBlocks - 1; i >= 0; --i)
                m_aOtherBlocks.Add(new Block());

            // init checksums
            m_aChecksums = new List<byte[]>();
        }


        //===================================================================================================
        /// <summary>
        /// Searches next prime number
        /// </summary>
        /// <param name="nStartWith"></param>
        /// <returns>Next prime number bigger than given parameter</returns>
        //===================================================================================================
        private static int FindNextPrime(
            int nStartWith
            )
        {
            lock (s_oFoundPrimes)
            {
                // add first 2 primes
                if (s_oFoundPrimes.Count == 0)
                {
                    s_oFoundPrimes.Add(2);
                    s_oFoundPrimes.Add(3);
                }

                int nLastFound = s_oFoundPrimes[s_oFoundPrimes.Count - 1];
                // if we already calculated the needed number of primes
                if (nLastFound > nStartWith)
                {
                    // then just find the needed one
                    for (int i = 0; i < s_oFoundPrimes.Count; ++i)
                        if (s_oFoundPrimes[i] > nStartWith)
                            return s_oFoundPrimes[i];
                };

                // continue searching after the end of the last found prime
                for (int i = nLastFound + 2; ; i += 2)
                {
                    bool bPrime = true;

                    for (int j = 1; j < s_oFoundPrimes.Count; ++j)
                    {
                        if ((i % s_oFoundPrimes[j]) == 0)
                        {
                            bPrime = false;
                            break;
                        }
                    }

                    if (bPrime)
                    {
                        s_oFoundPrimes.Add(i);

                        if (i > nStartWith)
                            return i;
                    }
                }
            }
        }




        //***************************************************************************************************
        /// <summary>
        /// This simple checksum calculator is used to verify
        /// that we can trust m_aChecksums
        /// </summary>
        //***************************************************************************************************
        private class CheckSumCalculator
        {
            //===============================================================================================
            // Member variables
            //===============================================================================================
            /// <summary>
            /// The stored checksum
            /// </summary>
            public readonly byte[] m_aChecksum = new byte[31];
            /// <summary>
            /// Current position in Checksum
            /// </summary>
            private int m_nPos;

            //===============================================================================================
            // Pproperties
            //===============================================================================================
            /// <summary>
            /// Gets the stored checksum
            /// </summary>
            public byte[] Checksum
            {
                get
                {
                    return m_aChecksum;
                }
            }

            //===============================================================================================
            /// <summary>
            /// Adds a byte to the checksum (XORs it somewhere)
            /// </summary>
            /// <param name="b">Byte to addd</param>
            //===============================================================================================
            public void AddByte(byte b)
            {
                m_aChecksum[m_nPos++] ^= b;
                if (m_nPos >= m_aChecksum.Length)
                    m_nPos = 0;
            }
            //===============================================================================================
            /// <summary>
            /// Adds a byte to the checksum (XORs it somewhere)
            /// </summary>
            /// <param name="by">Byte to addd</param>
            //===============================================================================================
            public void AddByte(int by)
            {
                m_aChecksum[m_nPos++] ^= (byte)by;
                if (m_nPos >= m_aChecksum.Length)
                    m_nPos = 0;
            }
        }







        //===================================================================================================
        /// <summary>
        /// Saves calculated information about the original file to stream
        /// </summary>
        /// <param name="oOutputStream">The stream to save to</param>
        //===================================================================================================
        public void SaveTo(
            System.IO.Stream oOutputStream
            )
        {
            // signature
            oOutputStream.WriteByte((byte)'S');
            oOutputStream.WriteByte((byte)'y');
            oOutputStream.WriteByte((byte)'n');
            oOutputStream.WriteByte((byte)'c');
            oOutputStream.WriteByte((byte)'F');
            oOutputStream.WriteByte((byte)'o');
            oOutputStream.WriteByte((byte)'l');
            oOutputStream.WriteByte((byte)'d');
            oOutputStream.WriteByte((byte)'e');
            oOutputStream.WriteByte((byte)'r');
            oOutputStream.WriteByte((byte)'s');
            oOutputStream.WriteByte((byte)' ');
            oOutputStream.WriteByte((byte)'S');
            oOutputStream.WriteByte((byte)'a');
            oOutputStream.WriteByte((byte)'v');
            oOutputStream.WriteByte((byte)'e');
            oOutputStream.WriteByte((byte)'d');
            oOutputStream.WriteByte((byte)' ');
            oOutputStream.WriteByte((byte)'I');
            oOutputStream.WriteByte((byte)'n');
            oOutputStream.WriteByte((byte)'f');
            oOutputStream.WriteByte((byte)'o');
            oOutputStream.WriteByte((byte)' ');
            oOutputStream.WriteByte((byte)'v');
            oOutputStream.WriteByte((byte)'2');
            oOutputStream.WriteByte((byte)'.');
            oOutputStream.WriteByte((byte)'0');
            oOutputStream.WriteByte(0x1A);

            // save the timestamp of the original file
            ulong ulToWriteBytewise = (ulong)(m_dtmFileTimestampUtc.Ticks);
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise <<8;
                oOutputStream.WriteByte(b);
            };

            // save the length of the original file
            ulToWriteBytewise = (ulong)m_lFileLength;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise <<8;
                oOutputStream.WriteByte(b);
            };

            // save the number of checksums (shall be same as number
            // of blocks in original file
            ulToWriteBytewise = (ulong)m_aChecksums.Count;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise <<8;
                oOutputStream.WriteByte(b);
            };

            // save the number of rows
            int nTotalRows = m_aOtherBlocks.Count > 0 ? 2 : 1;
            ulToWriteBytewise = m_aOtherBlocks.Count > 0 ? 2ul : 1ul;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise << 8;
                oOutputStream.WriteByte(b);
            };

            // save the number of blocks in first row
            ulToWriteBytewise = (ulong)m_aBlocks.Count;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise << 8;
                oOutputStream.WriteByte(b);
            };

            if (m_aOtherBlocks.Count > 0)
            {
                // save the number of blocks in second row
                ulToWriteBytewise = (ulong)m_aOtherBlocks.Count;
                for (int i = 7; i >= 0; --i)
                {
                    byte b = (byte)(ulToWriteBytewise >> 56);
                    ulToWriteBytewise = ulToWriteBytewise << 8;
                    oOutputStream.WriteByte(b);
                };
            }

            // save the blocks in first row, first block only partly, so
            // all other blocks are correctly alligned at physical blocks
            if (m_aBlocks.Count > 0)
            {
                Block? oBlock0 = m_aBlocks[0];

                // are we trying to save info of a non-restored file?
                if (oBlock0 == null)
                    throw new InvalidOperationException();

                oBlock0.WriteFirstPartTo(oOutputStream, oBlock0.Length - 28 - 32 - nTotalRows * 8);
                for (int i = 1; i < m_aBlocks.Count; ++i)
                {
                    Block? oBlock = m_aBlocks[i];

                    // are we trying to save info of a non-restored file?
                    if (oBlock == null)
                        throw new InvalidOperationException();

                    oBlock.WriteTo(oOutputStream);
                }


                if (m_aOtherBlocks.Count > 0)
                {
                    // save the blocks in second row
                    for (int i = 0; i < m_aOtherBlocks.Count; ++i)
                    {
                        Block? oBlock = m_aOtherBlocks[i];

                        // are we trying to save info of a non-restored file?
                        if (oBlock == null)
                            throw new InvalidOperationException();

                        oBlock.WriteTo(oOutputStream);
                    }
                }

                // after all blocks have been written at correct block offsets
                // write the rest of the first block. So the first block is split
                // for putting all other blocks at physical block boundaries
                oBlock0.WriteLastPartTo(oOutputStream, 28 + 32 + nTotalRows * 8);
            }

            CheckSumCalculator oChecksumOfChecksums = new CheckSumCalculator();

            // save the checksums of blocks of original file
            for (int i = 0; i < m_aChecksums.Count; ++i)
            {
                oOutputStream.Write(m_aChecksums[i], 0, m_aChecksums[i].Length);
                oChecksumOfChecksums.AddByte(m_aChecksums[i][0]);
                oChecksumOfChecksums.AddByte(m_aChecksums[i][1]);
                oChecksumOfChecksums.AddByte(m_aChecksums[i][2]);
            }

            // save the checksum of metadata, so we know if checksums are reliable
            oOutputStream.Write(oChecksumOfChecksums.Checksum, 0, oChecksumOfChecksums.Checksum.Length);

            // =======================================================================
            // at the end of the file we put a second copy of the most important
            // metadata, so if the first block of saved info is damaged this doesn't
            // lead to a total loss of the saved info
            // =======================================================================

            // since the signature needs to be at pre-defined position we write
            // the variable parts before it: 1) save the number of blocks in first row
            ulToWriteBytewise = (ulong)m_aBlocks.Count;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise << 8;
                oOutputStream.WriteByte(b);
            };

            if (m_aOtherBlocks.Count > 0)
            {
                // 2) save the number of blocks in second row
                ulToWriteBytewise = (ulong)m_aOtherBlocks.Count;
                for (int i = 7; i >= 0; --i)
                {
                    byte b = (byte)(ulToWriteBytewise >> 56);
                    ulToWriteBytewise = ulToWriteBytewise << 8;
                    oOutputStream.WriteByte(b);
                };
            }

            // signature (second time, at the end)
            oOutputStream.WriteByte((byte)'S');
            oOutputStream.WriteByte((byte)'y');
            oOutputStream.WriteByte((byte)'n');
            oOutputStream.WriteByte((byte)'c');
            oOutputStream.WriteByte((byte)'F');
            oOutputStream.WriteByte((byte)'o');
            oOutputStream.WriteByte((byte)'l');
            oOutputStream.WriteByte((byte)'d');
            oOutputStream.WriteByte((byte)'e');
            oOutputStream.WriteByte((byte)'r');
            oOutputStream.WriteByte((byte)'s');
            oOutputStream.WriteByte((byte)' ');
            oOutputStream.WriteByte((byte)'S');
            oOutputStream.WriteByte((byte)'a');
            oOutputStream.WriteByte((byte)'v');
            oOutputStream.WriteByte((byte)'e');
            oOutputStream.WriteByte((byte)'d');
            oOutputStream.WriteByte((byte)' ');
            oOutputStream.WriteByte((byte)'I');
            oOutputStream.WriteByte((byte)'n');
            oOutputStream.WriteByte((byte)'f');
            oOutputStream.WriteByte((byte)'o');
            oOutputStream.WriteByte((byte)' ');
            oOutputStream.WriteByte((byte)'v');
            oOutputStream.WriteByte((byte)'2');
            oOutputStream.WriteByte((byte)'.');
            oOutputStream.WriteByte((byte)'0');
            oOutputStream.WriteByte(0x1A);

            // save the timestamp of the original file
            ulToWriteBytewise = (ulong)(m_dtmFileTimestampUtc.Ticks);
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise << 8;
                oOutputStream.WriteByte(b);
            };

            // save the length of the original file
            ulToWriteBytewise = (ulong)m_lFileLength;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise << 8;
                oOutputStream.WriteByte(b);
            };

            // save the number of checksums (shall be same as number
            // of blocks in original file
            ulToWriteBytewise = (ulong)m_aChecksums.Count;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise << 8;
                oOutputStream.WriteByte(b);
            };

            // save the number of rows
            ulToWriteBytewise = m_aOtherBlocks.Count > 0 ? 2ul : 1ul;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise << 8;
                oOutputStream.WriteByte(b);
            };

            // write 0 since there is no additional data in the file at the moment.
            ulToWriteBytewise = 0ul;
            for (int i = 7; i >= 0; --i)
            {
                byte b = (byte)(ulToWriteBytewise >> 56);
                ulToWriteBytewise = ulToWriteBytewise << 8;
                oOutputStream.WriteByte(b);
            };

        }

        //===================================================================================================
        /// <summary>
        /// Analyzes a block, read from original file, for creating SavedInfo
        /// It is expected that all blocks are readable and come 
        /// sequentially from beginning to end of original file
        /// </summary>
        /// <param name="oBlockOfOriginalFile">The block of original file</param>
        /// <param name="lBlockIndex">Zero-based lBlockIndex of the block</param>
        //===================================================================================================
        public void AnalyzeForInfoCollection(
            Block oBlockOfOriginalFile, 
            long lBlockIndex)
        {
            if (m_aBlocks.Count == 0)
                return;

            // in case of analysis for info collection we assume there
            // are no read errors, and we have all blocks in row, since we created
            // and filled them on initialization
            Block? oBlockToXor = m_aBlocks[(int)(lBlockIndex % m_aBlocks.Count)];

            if (oBlockToXor == null)
                throw new InvalidOperationException();

             oBlockToXor.DoXor(oBlockOfOriginalFile);

            if (m_aOtherBlocks.Count > 0)
            {
                oBlockToXor = m_aOtherBlocks[(int)(lBlockIndex % m_aOtherBlocks.Count)];

                if (oBlockToXor == null)
                        throw new InvalidOperationException();
            
               oBlockToXor.DoXor(oBlockOfOriginalFile);
            }

            // if we can save checksum of the block in a list
            if (lBlockIndex < int.MaxValue)
            {
                // calc a checksum for later verification of the block
                // you may wonder why I used 3... Why not?
                byte[] checksum = new byte[3];
                int currentIndex = 0;
                foreach (byte by in oBlockOfOriginalFile)
                {
                    checksum[currentIndex++] ^= by;
                    if (currentIndex >= checksum.Length)
                        currentIndex = 0;
                }
                while (m_aChecksums.Count <= lBlockIndex)
                    m_aChecksums.Add(new byte[] { 0, 0, 0 });
                m_aChecksums[(int)lBlockIndex] = checksum;
            }
        }

    }
}
